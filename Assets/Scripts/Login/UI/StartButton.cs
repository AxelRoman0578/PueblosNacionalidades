using UnityEngine;
using UnityEngine.SceneManagement;

public class StartButton : MonoBehaviour
{
    public void ChangeScene(bool gotoLogin)
    {
        AuthManager.Instance.SetGoToLogin(gotoLogin);
        SceneManager.LoadScene((int)Constantes.LoginScenes.mainMenu);
    }
}
