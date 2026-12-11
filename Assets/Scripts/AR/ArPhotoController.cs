using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Vuforia;
using Image = UnityEngine.UI.Image;

public class ArPhotoController : MonoBehaviour
{
    public bool IsSelfie { get; private set; }
    public bool IsBusy { get; private set; }
    public string LastPhotoPath { get; private set; }
    public bool HasCharacter => lastCharacter != null;
    public int SnapshotMeshCount => snapshot ? snapshot.GetComponentsInChildren<Renderer>().Length : 0;
    static bool reinitializeVuforia;
    static string pendingMessage;
    Canvas overlay;
    RectTransform safeArea, backgroundFrame;
    CanvasGroup controls;
    RawImage selfieFeed, modelFeed, previewImage;
    GameObject preview;
    Text status, flipLabel;
    Button shutter, flip, back;
    WebCamTexture frontCamera;
    Transform lastCharacter;
    GameObject studio, snapshot;
    Camera studioCamera;
    RenderTexture modelTexture;
    readonly List<Mesh> bakedMeshes = new List<Mesh>();
    readonly List<Canvas> hiddenCanvases = new List<Canvas>();
    float nextCharacterScan, hideStatusAt;
    Vector3 baseSnapshotScale;
    Rect lastSafeArea;
    int screenWidth, screenHeight;
    Texture2D lastPhoto;

    void Awake() => BuildInterface();

    void Start()
    {
        if (reinitializeVuforia)
        {
            reinitializeVuforia = false;
            if (!VuforiaApplication.Instance.IsInitialized) VuforiaApplication.Instance.Initialize();
        }
        if (!string.IsNullOrEmpty(pendingMessage)) { ShowMessage(pendingMessage); pendingMessage = null; }
    }

    void Update()
    {
        if (lastSafeArea != Screen.safeArea || screenWidth != Screen.width || screenHeight != Screen.height)
        {
            lastSafeArea = Screen.safeArea; screenWidth = Screen.width; screenHeight = Screen.height;
            safeArea.anchorMin = lastSafeArea.position / new Vector2(screenWidth, screenHeight);
            safeArea.anchorMax = (lastSafeArea.position + lastSafeArea.size) / new Vector2(screenWidth, screenHeight);
        }
        if (Time.unscaledTime > hideStatusAt) status.text = "";
        if (Input.GetKeyDown(KeyCode.Escape)) GoBack();
        if (!IsSelfie && !IsBusy && Time.unscaledTime > nextCharacterScan)
        {
            nextCharacterScan = Time.unscaledTime + .3f;
            foreach (var animator in FindObjectsByType<Animator>(FindObjectsSortMode.None))
            {
                if (!animator.gameObject.activeInHierarchy) continue;
                if (animator.GetComponentInParent<ObserverBehaviour>() == null && SceneManager.GetActiveScene().name != "SurfaceReco") continue;
                if (animator.GetComponentsInChildren<Renderer>().Any(r => r.enabled && r.gameObject.activeInHierarchy))
                { lastCharacter = animator.transform; break; }
            }
        }
        if (IsSelfie && frontCamera && frontCamera.width > 16)
        {
            var parent = (RectTransform)backgroundFrame.parent;
            bool sideways = frontCamera.videoRotationAngle % 180 != 0;
            float displayedW = sideways ? frontCamera.height : frontCamera.width;
            float displayedH = sideways ? frontCamera.width : frontCamera.height;
            float scale = Mathf.Max(parent.rect.width / displayedW, parent.rect.height / displayedH);
            selfieFeed.rectTransform.sizeDelta = new Vector2(frontCamera.width, frontCamera.height) * scale;
            selfieFeed.rectTransform.localEulerAngles = new Vector3(0, 0, -frontCamera.videoRotationAngle);
            selfieFeed.uvRect = frontCamera.videoVerticallyMirrored ? new Rect(0, 1, 1, -1) : new Rect(0, 0, 1, 1);
            if (Input.touchCount == 2 && snapshot && !IsBusy && !preview.activeSelf)
            {
                var a = Input.GetTouch(0); var b = Input.GetTouch(1);
                float previous = Vector2.Distance(a.position - a.deltaPosition, b.position - b.deltaPosition);
                if (previous > 1)
                {
                    float ratio = Vector2.Distance(a.position, b.position) / previous;
                    float factor = Mathf.Clamp(snapshot.transform.localScale.x / baseSnapshotScale.x * ratio, .45f, 1.7f);
                    snapshot.transform.localScale = baseSnapshotScale * factor;
                }
            }
        }
    }

    public void CapturePhoto() { if (!IsBusy && !preview.activeSelf) StartCoroutine(Capture()); }
    public void ToggleSelfie()
    {
        if (IsBusy || preview.activeSelf) return;
        if (IsSelfie) { ReloadRecognition(); return; }
        if (!lastCharacter) { ShowMessage("Primero enfoca un marcador o elige un personaje."); return; }
        var device = WebCamTexture.devices.FirstOrDefault(d => d.isFrontFacing);
#if UNITY_EDITOR
        if (string.IsNullOrEmpty(device.name)) device = WebCamTexture.devices.FirstOrDefault();
#endif
        if (string.IsNullOrEmpty(device.name)) { ShowMessage("Este dispositivo no tiene cámara frontal disponible."); return; }
        StartCoroutine(EnterSelfie(device.name));
    }

    IEnumerator EnterSelfie(string device)
    {
        IsBusy = true; SetButtons(false);
        ShowMessage("Abriendo cámara frontal…", 15);
        try { CreateSnapshot(); }
        catch (Exception error)
        {
            Debug.LogWarning("No se pudo preparar el personaje para la selfie: " + error.Message);
            DisposeStudio(); IsBusy = false; SetButtons(true);
            ShowMessage("No se pudo preparar el personaje. Vuelve a seleccionarlo."); yield break;
        }
        foreach (var canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            if (canvas != overlay && canvas.enabled) { hiddenCanvases.Add(canvas); canvas.enabled = false; }
        // Release Vuforia's camera before opening another device. The original scene
        // is recreated on exit so observers and tracking start from a clean state.
        if (VuforiaApplication.Instance.IsInitialized) VuforiaApplication.Instance.Deinit();
        reinitializeVuforia = true;
        var vuforia = FindFirstObjectByType<VuforiaBehaviour>();
        if (vuforia) { vuforia.enabled = false; var camera = vuforia.GetComponent<Camera>(); if (camera) camera.enabled = false; }
        foreach (var behaviour in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
            if (behaviour is RayCast_Touch || behaviour is ObjectManipulator || behaviour is ObjectManipulatorSC || behaviour is UI_AR_Manager)
                behaviour.enabled = false;
        yield return null;
        yield return new WaitForSecondsRealtime(.35f);
        string failure = null;
        try
        {
            frontCamera = new WebCamTexture(device, 1920, 1080, 30);
            selfieFeed.texture = frontCamera;
            frontCamera.Play();
        }
        catch (Exception error) { failure = error.Message; }
        float timeout = Time.realtimeSinceStartup + 12;
        while (failure == null && frontCamera && frontCamera.width <= 16 && Time.realtimeSinceStartup < timeout) yield return null;
        if (failure != null || !frontCamera || !frontCamera.isPlaying || frontCamera.width <= 16)
        {
            pendingMessage = "No se pudo abrir la cámara frontal. Se restauró el reconocimiento.";
            ReloadRecognition(); yield break;
        }
        IsSelfie = true;
        backgroundFrame.gameObject.SetActive(true); modelFeed.gameObject.SetActive(true);
        flipLabel.text = "Cámara AR";
        IsBusy = false; SetButtons(true);
        ShowMessage("Arrastra el personaje para acomodarlo. Usa dos dedos para ajustar su tamaño.", 6);
    }

    IEnumerator Capture()
    {
        IsBusy = true; SetButtons(false);
        var canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None).Where(c => c != overlay && c.enabled).ToArray();
        foreach (var canvas in canvases) canvas.enabled = false;
        controls.alpha = 0;
        Texture2D photo = null;
        string errorMessage = null;
        try
        {
            yield return new WaitForEndOfFrame();
            try
            {
                photo = ScreenCapture.CaptureScreenshotAsTexture();
                if (!photo) throw new InvalidOperationException("No se generó la imagen.");
                LastPhotoPath = ArPhotoStorage.Save(photo.EncodeToPNG());
            }
            catch (Exception error) { errorMessage = error.Message; }
        }
        finally
        {
            controls.alpha = 1;
            foreach (var canvas in canvases) if (canvas) canvas.enabled = true;
            IsBusy = false; SetButtons(true);
        }
        if (errorMessage != null)
        {
            if (photo) Destroy(photo);
            Debug.LogWarning("No se pudo guardar la foto: " + errorMessage);
            ShowMessage("No se pudo guardar la foto. Comprueba el espacio disponible e inténtalo otra vez.");
            yield break;
        }
        if (lastPhoto) Destroy(lastPhoto);
        lastPhoto = photo;
        previewImage.texture = photo;
        previewImage.GetComponent<AspectRatioFitter>().aspectRatio = (float)photo.width / photo.height;
        preview.SetActive(true);
    }

    public void ClosePreview() { preview.SetActive(false); }
    public void GoBack()
    {
        if (IsBusy) return;
        if (preview.activeSelf) { ClosePreview(); return; }
        if (IsSelfie) { ReloadRecognition(); return; }
        SceneManager.LoadScene("Home");
    }
    void ReloadRecognition()
    {
        IsBusy = true;
        StopFrontCamera();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void MoveCharacter(Vector2 delta)
    {
        if (!IsSelfie || IsBusy || !snapshot || preview.activeSelf || Input.touchCount > 1) return;
        var p = snapshot.transform.position;
        p += new Vector3(delta.x / Screen.width * studioCamera.orthographicSize * 2 * studioCamera.aspect,
            delta.y / Screen.height * studioCamera.orthographicSize * 2, 0);
        p.x = Mathf.Clamp(p.x, -studioCamera.orthographicSize * studioCamera.aspect * .85f, studioCamera.orthographicSize * studioCamera.aspect * .85f);
        p.y = Mathf.Clamp(p.y, -1.1f, 1.1f);
        snapshot.transform.position = p;
    }

    void CreateSnapshot()
    {
        studio = new GameObject("SelfieStudio");
        snapshot = new GameObject("SelfieCharacter"); snapshot.transform.SetParent(studio.transform);
        var sourceRenderers = lastCharacter.GetComponentsInChildren<Renderer>(true);
        foreach (var source in sourceRenderers)
        {
            if (!source.gameObject.activeSelf) continue;
            Mesh mesh = null;
            if (source is SkinnedMeshRenderer skin)
            {
                if (!skin.sharedMesh) continue;
                mesh = new Mesh { name = "SelfiePose" }; skin.BakeMesh(mesh); mesh.RecalculateBounds(); bakedMeshes.Add(mesh);
            }
            else if (source is MeshRenderer && source.TryGetComponent<MeshFilter>(out var filter)) mesh = filter.sharedMesh;
            if (!mesh) continue;
            var part = new GameObject(source.name, typeof(MeshFilter), typeof(MeshRenderer));
            part.layer = 31;
            part.transform.SetParent(snapshot.transform, false);
            part.transform.SetPositionAndRotation(source.transform.position, source.transform.rotation);
            part.transform.localScale = source.transform.lossyScale;
            part.GetComponent<MeshFilter>().sharedMesh = mesh;
            part.GetComponent<MeshRenderer>().sharedMaterials = source.sharedMaterials;
        }
        var renderers = snapshot.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) throw new InvalidOperationException("El personaje no contiene mallas visibles.");
        snapshot.transform.rotation = Quaternion.LookRotation(Vector3.back, Vector3.up) * Quaternion.Inverse(lastCharacter.rotation);
        Bounds bounds = renderers[0].bounds;
        foreach (var renderer in renderers) bounds.Encapsulate(renderer.bounds);
        float scale = 2.0f / Mathf.Max(bounds.size.y, .001f);
        snapshot.transform.localScale = Vector3.one * scale;
        snapshot.transform.position = -bounds.center * scale;
        // A separate rendering camera keeps the cloned character visible without tracking a marker.
        studioCamera = new GameObject("SelfieCharacterCamera", typeof(Camera)).GetComponent<Camera>();
        studioCamera.transform.SetParent(studio.transform);
        studioCamera.transform.position = new Vector3(0, 0, -8);
        studioCamera.orthographic = true; studioCamera.orthographicSize = 1.6f;
        studioCamera.nearClipPlane = .01f; studioCamera.farClipPlane = 30;
        studioCamera.cullingMask = 1 << 31;
        studioCamera.clearFlags = CameraClearFlags.SolidColor;
        studioCamera.backgroundColor = Color.clear;
        float factor = Mathf.Min(1, 1920f / Mathf.Max(Screen.width, Screen.height));
        modelTexture = new RenderTexture(Mathf.Max(1, Mathf.RoundToInt(Screen.width * factor)), Mathf.Max(1, Mathf.RoundToInt(Screen.height * factor)), 24, RenderTextureFormat.ARGB32);
        modelTexture.Create(); studioCamera.targetTexture = modelTexture;
        studioCamera.aspect = (float)modelTexture.width / modelTexture.height;
        modelFeed.texture = modelTexture;
        snapshot.transform.position += new Vector3(studioCamera.aspect * .65f, -.35f, 0);
        baseSnapshotScale = snapshot.transform.localScale;
        var clear = new GameObject("SelfieViewCamera", typeof(Camera)).GetComponent<Camera>();
        clear.transform.SetParent(studio.transform); clear.cullingMask = 0;
        clear.clearFlags = CameraClearFlags.SolidColor; clear.backgroundColor = Color.black; clear.depth = 100;
    }

    void ShowMessage(string message, float seconds = 4) { status.text = message; hideStatusAt = Time.unscaledTime + seconds; }
    void SetButtons(bool value) { shutter.interactable = value; flip.interactable = value; back.interactable = value; }
    void StopFrontCamera() { if (frontCamera) { frontCamera.Stop(); Destroy(frontCamera); frontCamera = null; } }
    void DisposeStudio()
    {
        if (studioCamera) { studioCamera.enabled = false; studioCamera.targetTexture = null; }
        if (studio) { studio.SetActive(false); Destroy(studio); }
        if (modelTexture) { modelTexture.Release(); Destroy(modelTexture); modelTexture = null; }
        foreach (var mesh in bakedMeshes) if (mesh) Destroy(mesh);
        bakedMeshes.Clear();
    }
    void OnDestroy()
    {
        StopFrontCamera(); DisposeStudio();
        if (lastPhoto) Destroy(lastPhoto);
        foreach (var canvas in hiddenCanvases) if (canvas) canvas.enabled = true;
    }
    void OnApplicationPause(bool paused)
    {
        if (!IsSelfie || !frontCamera) return;
        if (paused) frontCamera.Stop(); else frontCamera.Play();
    }

    void BuildInterface()
    {
        var root = new GameObject("PhotoCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        root.transform.SetParent(transform, false);
        overlay = root.GetComponent<Canvas>(); overlay.renderMode = RenderMode.ScreenSpaceOverlay; overlay.sortingOrder = 32000;
        var scaler = root.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920); scaler.matchWidthOrHeight = .5f;
        backgroundFrame = Rect("SelfieBackground", root.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        backgroundFrame.localScale = new Vector3(-1, 1, 1);
        selfieFeed = Rect("FrontCamera", backgroundFrame, Vector2.one * .5f, Vector2.one * .5f, Vector2.zero, Vector2.zero).gameObject.AddComponent<RawImage>();
        selfieFeed.raycastTarget = false;
        backgroundFrame.gameObject.SetActive(false);
        modelFeed = Rect("CharacterView", root.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject.AddComponent<RawImage>();
        modelFeed.gameObject.AddComponent<ArPhotoDrag>().controller = this;
        modelFeed.gameObject.SetActive(false);
        safeArea = Rect("SafeArea", root.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        controls = safeArea.gameObject.AddComponent<CanvasGroup>();
        back = IconButton("BackButton", safeArea, new Vector2(1, 1), new Vector2(-90, -90), 132, ArPhotoIcon.Shape.Back, GoBack);
        AddLabel("Regresar", back.transform, new Vector2(0, -90), new Vector2(210, 45), 30);
        shutter = IconButton("CaptureButton", safeArea, new Vector2(.5f, 0), new Vector2(0, 150), 156, ArPhotoIcon.Shape.Shutter, CapturePhoto);
        AddLabel("Foto", shutter.transform, new Vector2(0, -105), new Vector2(200, 45), 36);
        flip = IconButton("SelfieButton", safeArea, new Vector2(.5f, 0), new Vector2(220, 150), 132, ArPhotoIcon.Shape.Flip, ToggleSelfie);
        flipLabel = AddLabel("Selfie", flip.transform, new Vector2(0, -105), new Vector2(210, 45), 34);
        status = AddLabel("", safeArea, new Vector2(0, 350), new Vector2(850, 150), 36);
        status.rectTransform.anchorMin = status.rectTransform.anchorMax = new Vector2(.5f, 0);
        preview = Rect("PhotoPreview", root.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject;
        preview.AddComponent<Image>().color = new Color(.025f, .045f, .065f, .98f);
        var panel = Rect("PreviewSafeArea", preview.transform, new Vector2(.06f, .14f), new Vector2(.94f, .86f), Vector2.zero, Vector2.zero);
        previewImage = Rect("SavedPhoto", panel, Vector2.one * .5f, Vector2.one * .5f, Vector2.zero, Vector2.zero).gameObject.AddComponent<RawImage>();
        previewImage.gameObject.AddComponent<AspectRatioFitter>().aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        var title = AddLabel("Foto guardada", preview.transform, Vector2.zero, new Vector2(900, 80), 45);
        title.rectTransform.anchorMin = title.rectTransform.anchorMax = new Vector2(.5f, .94f);
        var done = IconButton("ClosePreview", preview.transform, new Vector2(.5f, .075f), Vector2.zero, 128, ArPhotoIcon.Shape.Close, ClosePreview);
        AddLabel("Continuar", done.transform, new Vector2(0, -84), new Vector2(350, 45), 26);
        preview.SetActive(false);
    }

    static RectTransform Rect(string name, Transform parent, Vector2 min, Vector2 max, Vector2 position, Vector2 size)
    {
        var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(parent, false); r.anchorMin = min; r.anchorMax = max; r.anchoredPosition = position; r.sizeDelta = size;
        return r;
    }
    static Button IconButton(string name, Transform parent, Vector2 anchor, Vector2 position, float size, ArPhotoIcon.Shape shape, UnityEngine.Events.UnityAction action)
    {
        var r = Rect(name, parent, anchor, anchor, position, new Vector2(size, size));
        var icon = r.gameObject.AddComponent<ArPhotoIcon>(); icon.shape = shape; icon.color = Color.white;
        var button = r.gameObject.AddComponent<Button>(); button.targetGraphic = icon;
        var colors = button.colors; colors.highlightedColor = new Color(1, .82f, .42f); colors.pressedColor = new Color(1, .7f, .2f); colors.disabledColor = new Color(.5f, .5f, .5f); button.colors = colors;
        var nav = button.navigation; nav.mode = Navigation.Mode.None; button.navigation = nav;
        button.onClick.AddListener(action);
        return button;
    }
    static Text AddLabel(string text, Transform parent, Vector2 position, Vector2 size, int fontSize)
    {
        var label = Rect("Label", parent, Vector2.one * .5f, Vector2.one * .5f, position, size).gameObject.AddComponent<Text>();
        label.text = text; label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = fontSize; label.alignment = TextAnchor.MiddleCenter; label.color = Color.white; label.raycastTarget = false;
        label.gameObject.AddComponent<Outline>().effectDistance = new Vector2(1.5f, -1.5f);
        return label;
    }
}
