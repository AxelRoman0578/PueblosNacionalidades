using System.Collections;
using UnityEngine;

public class LoadingPanel : MonoBehaviour
{
    public GameObject panel;
    
    private IEnumerator Start()
    {
        // Esperar hasta que AuthManager esté completamente inicializado
        yield return new WaitUntil(() => AuthManager.Instance != null);

        if (panel == null)
        {
            yield break;
        }

        panel.SetActive(false);
        AuthManager.Instance.OnIsLoadingChange += ShowLoading;
    }

    void ShowLoading(bool show) => panel.SetActive(show);

    void OnDestroy()
    {
        if (AuthManager.Instance != null)
        {
            AuthManager.Instance.OnIsLoadingChange -= ShowLoading;
        }
    }
}
