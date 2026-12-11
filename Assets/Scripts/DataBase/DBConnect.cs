using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Proyecto26;
using System.Linq;
using TMPro;
using System;

public class DBConnect : MonoBehaviour
{
    public TMP_InputField fullnameText;
    public TMP_InputField emailText;
    public TMP_InputField passwordText;
    public TMP_InputField edadText;
    public TMP_Dropdown generoDropdown;
    public TMP_Dropdown usuarioUTPLDropdown;
    public TMP_Dropdown provinciaDropdown;

    public static string fullname;
    public static string email;
    public static string password;
    public static string edad;
    public static string genero;
    public static string usuarioUTPL;
    public static string provincia;

    public void OnSaveData()
    {
        fullname = fullnameText.text;
        email = emailText.text;
        password = "";
        edad = edadText.text;
        genero = generoDropdown.options[generoDropdown.value].text;
        usuarioUTPL = usuarioUTPLDropdown.options[usuarioUTPLDropdown.value].text;
        provincia = provinciaDropdown.options[provinciaDropdown.value].text;

        PlayerPrefs.SetString("fullname", fullnameText.text);
        PlayerPrefs.SetString("email", emailText.text);
        PlayerPrefs.DeleteKey("password");
        PlayerPrefs.SetString("edad", edadText.text);
        PlayerPrefs.SetString("genero", generoDropdown.options[generoDropdown.value].text);
        PlayerPrefs.SetString("usuarioUTPL", usuarioUTPLDropdown.options[usuarioUTPLDropdown.value].text);
        PlayerPrefs.SetString("provincia", provinciaDropdown.options[provinciaDropdown.value].text);

        PutToDatabase();
    }

    private void PutToDatabase()
    {
        // Generar un ID único para cada usuario
        string userId = Guid.NewGuid().ToString();

        // Crear un objeto UserDB con los datos ingresados
        UserDB usuario = new UserDB(fullname, edad, genero, usuarioUTPL, provincia);

        // Guardar los datos del usuario en Firebase utilizando el ID como clave
        RestClient.Put("https://pueblos-y-nacionalidades-f4fd9-default-rtdb.firebaseio.com/usuarios/" + userId + ".json", usuario);
    }
}
