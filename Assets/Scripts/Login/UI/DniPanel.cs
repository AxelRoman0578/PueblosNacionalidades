using UnityEngine;
using TMPro;
using System.Collections;

/*public class DniPanel : MonoBehaviour
{
    public GameObject dniPanel;
    public TMP_InputField dniField;
    bool dniReady;

    void Start()
    {
        dniPanel.SetActive(false);
        dniReady = false;
    }

    public void SendDNI() => dniReady = true;

    public IEnumerator AskUserDNI(System.Action<string>callback)
    {
        dniPanel.SetActive(true);
        Debug.Log("SE ACTIVA EL PANEL ESPERANDO EL NUMERO DE CEDULA");
        yield return new WaitUntil(() => dniReady == true);
        Debug.Log("YA ESTÁ LISTO EL DNI");
        dniPanel.SetActive(false);
        dniReady = false;
        callback(dniField.text);
    }
}*/
