using UnityEngine;

public class LogOutButton : MonoBehaviour
{
    public void LogOut()
    {
        AuthManager.Instance.LogOut();
    }
}
