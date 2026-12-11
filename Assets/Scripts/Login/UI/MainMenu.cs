using UnityEngine;
using TMPro;
public class MainMenu : MonoBehaviour
{
    public TextMeshProUGUI warningSocialLoginText;

    void Awake()
    {
        AuthManager.Instance.OnLoginMessageChange += UpdateMessage;
        this.gameObject.SetActive(AuthManager.Instance.goToLogin);
    }

    void UpdateMessage(string newVal) => warningSocialLoginText.text = newVal;
    
    public void GoogleLogin() => AuthManager.Instance.GoogleLoginButton();

    void OnDestroy() => AuthManager.Instance.OnLoginMessageChange -= UpdateMessage;

}
