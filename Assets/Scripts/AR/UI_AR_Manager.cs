using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class UI_AR_Manager : MonoBehaviour
{
    public Text Identified_TargetName;
    [SerializeField] private GameObject _Cont_GIF_Rec_Ima;

    Audio_Manager audioManager;

    // SCRIPT PARA CAMBIAR EL SPRITE AL BOTON DE GÉNERO CUANDO SE CAMBIA DE GENERO
    [SerializeField] private Sprite[] buttonSpritesGender;
    [SerializeField] private Image targetButtonGender;
    
    // SCRIPT PARA CAMBIAR EL COLOR EL FONDO DEL TITULO DE ACUERDO AL PUEBLO O NACIONALIDAD
    [SerializeField] private Sprite[] buttonSpritesTitle;
    [SerializeField] private Image targetButtonTitle;

    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private string targetName;

    string textoAfroecuatorianos, textoAwa, textoChachi, textoEpera, textoHuancavilca, textoManta, textoMontubio, textoTsa_Chila;
    string textoChibuleo, textoKañari, textoKaranki, textoKayambi, textoKisapincha, textoKitukara, textoNatabuela, textoOtavalo, textoPanzaleo, textoPastos, textoPuruha, textoSalasaka, textoSaraguro, textoTomabela, textoWaranka;
    string textoAi_cofan, textoAchuar, textoAndoa, textoKichwa, textoSecoya, textoShiwiar, textoShuar, textoSiona, textoWaorani, textoZapara;   

    private void Start()
    {
        textoAfroecuatorianos = TextosVestimenta.AFROECUATORIANOS;
        textoAwa = TextosVestimenta.AWÁ;
        textoChachi = TextosVestimenta.CHACHI;
        textoEpera = TextosVestimenta.EPERA;
        textoHuancavilca = TextosVestimenta.HUANCAVILCA;
        textoManta = TextosVestimenta.MANTA;
        textoMontubio = TextosVestimenta.MONTUBIO;
        textoTsa_Chila = TextosVestimenta.TSA_CHILA;
        textoChibuleo = TextosVestimenta.CHIBULEO;
        textoKañari = TextosVestimenta.KAÑARI;
        textoKaranki = TextosVestimenta.KARANKI;
        textoKayambi = TextosVestimenta.KAYAMBI;
        textoKisapincha = TextosVestimenta.KISAPINCHA;
        textoKitukara = TextosVestimenta.KITUKARA;
        textoNatabuela = TextosVestimenta.NATABUELA;
        textoOtavalo = TextosVestimenta.OTAVALO;
        textoPanzaleo = TextosVestimenta.PANZALEO;
        textoPastos = TextosVestimenta.PASTOS;
        textoPuruha = TextosVestimenta.PURUHÁ;
        textoSalasaka = TextosVestimenta.SALASAKA;
        textoSaraguro = TextosVestimenta.SARAGURO;
        textoTomabela = TextosVestimenta.TOMABELA;
        textoWaranka = TextosVestimenta.WARANKA;
        textoAi_cofan = TextosVestimenta.AI_COFAN;
        textoAchuar = TextosVestimenta.ACHUAR;
        textoAndoa = TextosVestimenta.ANDOA;
        textoKichwa = TextosVestimenta.KICHWA;
        textoSecoya = TextosVestimenta.SECOYA;
        textoShiwiar = TextosVestimenta.SHIWIAR;
        textoShuar = TextosVestimenta.SHUAR;
        textoSiona = TextosVestimenta.SIONA;
        textoWaorani = TextosVestimenta.WAORANI;
        textoZapara = TextosVestimenta.ZÁPARA;
        audioManager = Audio_Manager.Instance;
        // Asegúrate de que el diccionario de audio se llene antes de usarlo
        audioManager.StartCoroutine(audioManager.PopulateAudioDictionary());
    }
    private static UI_AR_Manager _instance;
    public static UI_AR_Manager Instance
    {
        get
        {
            if (_instance == null)
            {
                // Busca la instancia existente en la escena
                _instance = FindFirstObjectByType<UI_AR_Manager>();

                // Si no se encuentra, crea un nuevo GameObject y agrega el componente GameObjectManager
                if (_instance == null)
                {
                    GameObject managerObject = new GameObject("UI_AR_Manager");
                    _instance = managerObject.AddComponent<UI_AR_Manager>();
                }
            }
            return _instance;
        }
    }
    private void Update()
    {
        targetName = Identified_TargetName.text;

        if (targetName == "Identificando")
        {
            _Cont_GIF_Rec_Ima.SetActive(true);
            ChangeSpriteTitle(0);
            _text.text = "La descripción de la vestimenta de un pueblo y nacionalidad aparecerá en el siguiente recuadro una vez enfoque hacia un marcador.";
        }
        else
        {
            _Cont_GIF_Rec_Ima.SetActive(false);
            switch(targetName){

                //  COSTA
                //  AMARILLO
                //  CERO 0

                case "AFROECUATORIANOS":
                    ChangeSpriteTitle(0);
                    _text.text = textoAfroecuatorianos;
                break;

                case "AWÁ":
                    ChangeSpriteTitle(0);
                    _text.text = textoAwa;
                break;

                case "CHACHI":
                    ChangeSpriteTitle(0);
                    _text.text = textoChachi;
                break;

                case "ÉPERA":
                    ChangeSpriteTitle(0);
                    _text.text = textoEpera;
                break;

                case "HUANCAVILCA":
                    ChangeSpriteTitle(0);
                    _text.text = textoHuancavilca;
                break;

                case "MANTA":
                    ChangeSpriteTitle(0);
                    _text.text = textoManta;
                break;

                case "MONTUBIO":
                    ChangeSpriteTitle(0);
                    _text.text = textoMontubio;
                break;

                case "TSA'CHILA":
                    ChangeSpriteTitle(0);
                    _text.text = textoTsa_Chila;
                break;

                // SIERRA
                // ROJO
                // UNO 1

                case "CHIBULEO":
                    ChangeSpriteTitle(1);
                    _text.text = textoChibuleo;
                break;

                case "KAÑARI":
                    ChangeSpriteTitle(1);
                    _text.text = textoKañari;
                break;

                case "KARANKI":
                    ChangeSpriteTitle(1);
                    _text.text = textoKaranki;
                break;

                case "KAYAMBI":
                    ChangeSpriteTitle(1);
                    _text.text = textoKayambi;
                break;

                case "KISAPINCHA":
                    ChangeSpriteTitle(1);
                    _text.text = textoKisapincha;
                break;

                case "KITUKARA":
                    ChangeSpriteTitle(1);
                    _text.text = textoKitukara;
                break;

                case "NATABUELA":
                    ChangeSpriteTitle(1);
                    _text.text = textoNatabuela;
                break;

                case "OTAVALO":
                    ChangeSpriteTitle(1);
                    _text.text = textoOtavalo;
                break;

                case "PANZALEO":
                    ChangeSpriteTitle(1);
                    _text.text = textoPanzaleo;
                break;

                case "PASTOS":
                    ChangeSpriteTitle(1);
                    _text.text = textoPastos;
                break;

                case "PURUHÁ":
                    ChangeSpriteTitle(1);
                    _text.text = textoPuruha;
                break;

                case "SALASAKA":
                    ChangeSpriteTitle(1);
                    _text.text = textoSalasaka;
                break;

                case "SARAGURO":
                    ChangeSpriteTitle(1);
                    _text.text = textoSaraguro;
                break;

                case "TOMABELA":
                    ChangeSpriteTitle(1);
                    _text.text = textoTomabela;
                break;

                case "WARANKA":
                    ChangeSpriteTitle(1);
                    _text.text = textoWaranka;
                break;

                //  AMAZONIA
                //  VERDE
                //  DOS 2
                
                case "ACHUAR":
                    ChangeSpriteTitle(2);
                    _text.text = textoAchuar;
                break;

                case "ANDOA":
                    ChangeSpriteTitle(2);
                    _text.text = textoAndoa;
                break;

                case "AI'COFAN":
                    ChangeSpriteTitle(2);
                    _text.text = textoAi_cofan;
                break;

                case "KICHWA":
                    ChangeSpriteTitle(2);
                    _text.text = textoKichwa;
                break;

                case "SECOYA":
                    ChangeSpriteTitle(2);
                    _text.text = textoSecoya;
                break;

                case "SHIWIAR":
                    ChangeSpriteTitle(2);
                    _text.text = textoShiwiar;
                break;

                case "SHUAR":
                    ChangeSpriteTitle(2);
                    _text.text = textoShuar;
                break;

                case "SIONA":
                    ChangeSpriteTitle(2);
                    _text.text = textoSiona;
                break;

                case "WAORANI":
                    ChangeSpriteTitle(2);
                    _text.text = textoWaorani;
                break;

                case "ZÁPARA":
                    ChangeSpriteTitle(2);
                    _text.text = textoZapara;
                break;
            }               
        }
    }

    public void PlayAudioOrg()
    {
        Debug.Log("PlayAudioOrg called for targetName: " + targetName);
        if (audioManager.audioDictionary.ContainsKey(targetName) && audioManager.audioDictionary[targetName].Length > 0 && audioManager.audioDictionary[targetName][0])
        {
            AudioSource[] audios = audioManager.audioDictionary[targetName];
            StopAllAudio();
            audios[0].Play(); 
            Debug.Log("Playing audio: " + audios[0].clip.name);
        }
        else
        {
            Debug.LogWarning("No audio found for key: " + targetName);
        }
    }

    public void PlayAudioSub()
    {
        Debug.Log("PlayAudioSub called for targetName: " + targetName);
        if (audioManager.audioDictionary.ContainsKey(targetName) && audioManager.audioDictionary[targetName].Length > 1 && audioManager.audioDictionary[targetName][1])
        {
            AudioSource[] audios1 = audioManager.audioDictionary[targetName];
            StopAllAudio();
            audios1[1].Play(); 
            Debug.Log("Playing audio: " + audios1[1].clip.name);
        }
        else
        {
            Debug.LogWarning("No audio found for key: " + targetName);
        }
    }

    public void PlayAudioVestimenta()
    {
        Debug.Log("PlayAudioVestimenta called for targetName: " + targetName);
        if (audioManager.audioDictionary.ContainsKey(targetName) && audioManager.audioDictionary[targetName].Length > 2 && audioManager.audioDictionary[targetName][2])
        {
            AudioSource[] audios2 = audioManager.audioDictionary[targetName];
            StopAllAudio();
            audios2[2].Play(); 
            Debug.Log("Playing audio: " + audios2[2].clip.name);
        }
        else
        {
            Debug.LogWarning("No audio found for key: " + targetName);
        }
    }

    public void PlayAudioViv()
    {
        Debug.Log("PlayAudioViv called for targetName: " + targetName);
        if (audioManager.audioDictionary.ContainsKey(targetName) && audioManager.audioDictionary[targetName].Length > 3 && audioManager.audioDictionary[targetName][3])
        {
            AudioSource[] audios3 = audioManager.audioDictionary[targetName];
            StopAllAudio();
            audios3[3].Play(); 
            Debug.Log("Playing audio: " + audios3[3].clip.name);
        }
        else
        {
            Debug.LogWarning("No audio found for key: " + targetName);
        }
    }

    

    public void StopAllAudio()
    {
        AudioSource[] allAudios = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        foreach (AudioSource audio in allAudios)
        {
            audio.Stop();
        }
    }
    
    public void ChangeSpriteGender(){
        targetButtonGender.sprite = targetButtonGender.sprite == buttonSpritesGender[0] ? buttonSpritesGender[1] : buttonSpritesGender[0];
    }
    

    public void ChangeSpriteTitle(int flag){
        if (flag >= 0 && flag < buttonSpritesTitle.Length)
        {
            targetButtonTitle.sprite = buttonSpritesTitle[flag];
        }
    }

    public void PlayAnimation()
    {
    Animator[] animators = FindObjectsByType<Animator>(FindObjectsSortMode.None);
    foreach (Animator animator in animators)
    {
        if (animator != null)
        {
            Debug.Log("Playing animation 'saludo' on: " + animator.gameObject.name);
            animator.Play("saludo");
        }
        else
        {
            Debug.LogWarning("Animator is null.");
        }
    }
}
}
