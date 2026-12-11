using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class EmailLoginForm : MonoBehaviour
{
    public TMP_InputField emailField;
    public TMP_InputField passwordField;
    public TextMeshProUGUI warningLoginText;
    public Button loginButton;
    public Toggle rememberMe;

    Dictionary<FieldType, bool> inputsValids = new Dictionary<FieldType, bool>();

    enum FieldType
    {
        emailField,
        passwordField
    }


    void Start()
    {
        AuthManager.Instance.OnLoginMessageChange += UpdateMessage;

        loginButton.interactable = false;

        rememberMe.onValueChanged.AddListener(delegate { AuthManager.Instance.SetRememberMe(rememberMe.isOn); });

        emailField.onEndEdit.AddListener(delegate { ValidateField(emailField.text, FieldType.emailField); });
        inputsValids.Add(FieldType.emailField, false);

        passwordField.onEndEdit.AddListener(delegate { ValidateField(passwordField.text, FieldType.passwordField); });
        inputsValids.Add(FieldType.passwordField, false);
    }

    void UpdateMessage(string newVal) => warningLoginText.text = newVal;

    public void Login()
    {
        //se "limpian" los input fields de espacios al inicio y final del string
        string email = emailField.text.Trim().ToLower();
        string password = passwordField.text;

        //se guarda la preferencia del user
        PlayerPrefs.SetInt("rememberMe", rememberMe.isOn ? 1 : 0);
        PlayerPrefs.Save();

        AuthManager.Instance.EmailLoginButton(email, password);
    }

    void ValidateField(string fieldValue, FieldType fieldType)
    {
        bool isEmpty = fieldValue == "";
        string message = "";

        switch (fieldType)
        {
            case FieldType.emailField:
                message = isEmpty ? "Missing Email/Username" : "";
                break;
            case FieldType.passwordField:
                message = isEmpty ? "Missing Password" : "";
                break;
            default:
                message = "";
                break;
        }
        //si message es vacio, el field es valido
        inputsValids[fieldType] = message == "";
        warningLoginText.text = message;
        //reviso si ya se puede activar el boton
        CheckRegisterButtonActivation();
    }

    void CheckRegisterButtonActivation()
    {
        bool inputsAllValid = true;
        foreach (var inputPair in inputsValids)
        {
            if (inputPair.Value == false)
            {
                inputsAllValid = false;
                break;
            }
        }
        loginButton.interactable = inputsAllValid;
    }

    void OnDestroy() => AuthManager.Instance.OnLoginMessageChange -= UpdateMessage;
}
