using UnityEngine;

public class DeleteAcountButton : MonoBehaviour
{
    public void DeleteAccount()
    {
        AuthManager.Instance.DeleteAccount();
    }
}

