using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SplashScreenController : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(StartLogin());
    }

    IEnumerator StartLogin(){
        yield return new WaitForSeconds(4f);
        SceneManager.LoadSceneAsync((int)Constantes.LoginScenes.start);
    }
}
