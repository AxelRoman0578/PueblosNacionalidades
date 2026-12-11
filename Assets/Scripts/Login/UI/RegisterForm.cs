using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Collections;

public class RegisterForm : MonoBehaviour
{
    public TMP_InputField fullNameField;
    public TMP_InputField emailField;
    public TMP_InputField passwordField;
    public TMP_InputField passwordVerifyField;
    public Button registerButton;
    public TMP_Text warningRegisterText;
    public TMP_InputField edadField;
    public TMP_Dropdown generoField;
    public TMP_Dropdown ciudadField;
    public TMP_Dropdown usuarioUTPLField;
    public GameObject exitoRegistro;

    Dictionary<FieldType, bool> inputsValids = new Dictionary<FieldType, bool>();

    enum FieldType
    {
        fullNameField,
        emailField,
        passwordField,
        passwordVerifyField,
        edadField,
        generoField,
        ciudadField,
        usuarioUTPLField,
    }

    void Awake() => AuthManager.Instance.OnRegisterMessageChange += VariableChangeHandler;

    void Start()
    {

        this.gameObject.SetActive(!AuthManager.Instance.goToLogin);        

        //Agrego un listener al evento de fin de edicion de los inputs para triggerear la funcion de validacion

        fullNameField.onValueChanged.AddListener(delegate {ValidateField(fullNameField.text, FieldType.fullNameField);});
        inputsValids.Add(FieldType.fullNameField, false);

        emailField.onValueChanged.AddListener(delegate {ValidateField(emailField.text, FieldType.emailField);});
        inputsValids.Add(FieldType.emailField, false);

        passwordField.onValueChanged.AddListener(delegate {
            ValidateField(passwordField.text, FieldType.passwordField);
            ValidateField(passwordVerifyField.text, FieldType.passwordVerifyField);
        });
        inputsValids.Add(FieldType.passwordField, false);

        passwordVerifyField.onValueChanged.AddListener(delegate {ValidateField(passwordVerifyField.text, FieldType.passwordVerifyField);});
        inputsValids.Add(FieldType.passwordVerifyField, false);

        edadField.onValueChanged.AddListener(delegate {ValidateField(edadField.text, FieldType.edadField);});
        inputsValids.Add(FieldType.edadField, false);

        generoField.onValueChanged.AddListener(delegate {ValidateField(generoField.options[generoField.value].text, FieldType.generoField);});
        inputsValids.Add(FieldType.generoField, false);

        ciudadField.onValueChanged.AddListener(delegate {ValidateField(ciudadField.options[ciudadField.value].text, FieldType.ciudadField);});
        inputsValids.Add(FieldType.ciudadField, false);

        usuarioUTPLField.onValueChanged.AddListener(delegate {ValidateField(usuarioUTPLField.options[usuarioUTPLField.value].text, FieldType.usuarioUTPLField);});
        inputsValids.Add(FieldType.usuarioUTPLField, false);

        registerButton.interactable = false;
        exitoRegistro.SetActive(false);
    }

    private void VariableChangeHandler(string newVal) => warningRegisterText.text = newVal;

    public void RegisterButton()
    {
        //se "limpian" los input fields de espacios al inicio y final del string
        string email = emailField.text.Trim().ToLower();
        string password = passwordField.text;
        string fullName = fullNameField.text.Trim();
        string edad = edadField.text.Trim();
        string genero = generoField.options[generoField.value].text.Trim();
        string ciudad = ciudadField.options[ciudadField.value].text.Trim();
        string usuarioUTPL = usuarioUTPLField.options[usuarioUTPLField.value].text.Trim();

        StartCoroutine(RegistroYManejo(email, password, fullName, edad, genero, ciudad, usuarioUTPL));
    }

    private IEnumerator RegistroYManejo(string email, string password, string fullName, string edad, string genero, string ciudad, string usuarioUTPL)
    {
        AuthManager.Instance.RegisterButton(email, password, fullName, edad, genero, ciudad, usuarioUTPL);

        // Esperar hasta que el registro esté completo
        while (AuthManager.Instance.IsRegistering)
        {
            yield return null;
        }

        if (!AuthManager.Instance.GetRegistroExitoso()) yield break;
        // El registro está completo, proceder con el resto de las operaciones
        ActivarExitoRegistro();
        ClearInputFields();

        AuthManager.Instance.SetRegistroExitoso(false);
    }

    void ClearInputFields()
    {
        emailField.text = "";
        passwordField.text = "";
        passwordVerifyField.text = "";
        fullNameField.text = "";
        edadField.text = "";
        generoField.value = 0; // Establecer el valor predeterminado del dropdown
        ciudadField.value = 0; // Establecer el valor predeterminado del dropdown
        usuarioUTPLField.value = 0; // Establecer el valor predeterminado del dropdown
    }

    public void ActivarExitoRegistro()
    {
        exitoRegistro.SetActive(true);
    }

    void ValidateField(string fieldValue, FieldType fieldType)
    {
        bool isEmpty = string.IsNullOrWhiteSpace(fieldValue);
        string message = "";

        switch (fieldType)
        {
            case FieldType.fullNameField:
                message = isEmpty ? "Missing Full Name" : "";
                break;
            case FieldType.emailField:
                if(isEmpty)
                    message = "Missing Email";
                else
                    if(!Regex.IsMatch(fieldValue.Trim(), @"^[^\s@]+@[^\s@]+\.[^\s@]+$", RegexOptions.IgnoreCase))
                        message = "Email Invalido";
                break;
            case FieldType.passwordField:
                message = isEmpty || fieldValue.Length < 6 ? "La contraseña debe tener al menos 6 caracteres" : "";
                break;
            case FieldType.passwordVerifyField:
                if (isEmpty || passwordField.text != fieldValue)
                    message = "Password Does Not Match";
                break;
            case FieldType.generoField:
                if(isEmpty)
                    message = "Falta el Género";
                else
                    if (generoField.options[generoField.value].text == "Género")
                        message = "Género no seleccionado";
                break;
            case FieldType.ciudadField:
                if(isEmpty)
                    message = "Falta la Ciudad";
                else
                    if (ciudadField.value == 0)
                        message = "Ciudad no seleccionada";
                break;
            case FieldType.edadField:
                if (!int.TryParse(fieldValue, out int edad) || edad < 1 || edad > 120)
                    message = "Ingresa una edad válida";
                break;
            case FieldType.usuarioUTPLField:
                if (usuarioUTPLField.value == 0) message = "Selecciona si eres usuario UTPL";
                break;
            default:
                message = "";
                break;
        }
        //si message es vacio, el field es valido
        inputsValids[fieldType] = message == "";
        warningRegisterText.text = message;
        //reviso si ya se puede activar el boton
        CheckRegisterButtonActivation();
    }

    void CheckRegisterButtonActivation()
    {
        bool inputsAllValid = true;
        foreach (var inputPair in inputsValids)
        {
            if(inputPair.Value == false)
            {
                inputsAllValid = false;
                break;
            }
        }
        registerButton.interactable = inputsAllValid;
    }

    void OnDestroy()
    {
        if (AuthManager.Instance != null)
            AuthManager.Instance.OnRegisterMessageChange -= VariableChangeHandler;
    }

}
