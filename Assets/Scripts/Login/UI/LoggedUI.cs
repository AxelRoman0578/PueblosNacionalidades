using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class LoggedUI : MonoBehaviour
{
    public Image profilePic;
    public TextMeshProUGUI fullName;
    public TextMeshProUGUI email;
    public TextMeshProUGUI dni;
    User user = null;

    void Start() => StartCoroutine(SetUser());

    //El set del user es una corutina ya que se debe esperar a recibir efectivamente la data para 
    //poder mostrarla en la UI
    IEnumerator SetUser()
    {
        yield return new WaitUntil(() => AuthManager.Instance != null &&
            !string.IsNullOrEmpty(AuthManager.Instance.GetLoggedInUser()?.email));
        user = AuthManager.Instance.GetLoggedInUser();
        fullName.text += $"\n{user.fullName}";
        email.text += $"\n{user.email}";
        AuthManager.Instance.SetLoggedUserProfilePic(user.photoUrl, profilePic);
    }
}
