using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using Firebase.Extensions;
using System.Text.RegularExpressions;
using Google;
using System.Threading.Tasks;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using System;

public class AuthManager : MonoBehaviour
{

    [Header("Firebase")]
    public DependencyStatus dependencyStatus;
    public FirebaseAuth auth;
    public FirebaseUser User;
    FirebaseFirestore db;

    //Login variables
    [Header("Login")]
    public bool rememberUser;
    private string _loginMessage = "";
    public string LoginMessage
    {
        get { return _loginMessage; }
        set
        {
            if (_loginMessage == value) return;
            _loginMessage = value;
            OnLoginMessageChange?.Invoke(_loginMessage);
        }
    }
    public delegate void OnLoginMessageChangeDelegate(string newVal);
    public event OnLoginMessageChangeDelegate OnLoginMessageChange;

    //Register variables
    [Header("Register")]
    private string _registerMessage = "";
    public string RegisterMessage
    {
        get { return _registerMessage; }
        set
        {
            if (_registerMessage == value) return;
            _registerMessage = value;
            OnRegisterMessageChange?.Invoke(_registerMessage);
        }
    }
    public delegate void OnRegisterMessageChangeDelegate(string newVal);
    public event OnRegisterMessageChangeDelegate OnRegisterMessageChange;

    //Variables para el Loading
    private bool _isLoading;
    public bool IsLoading
    {
        get { return _isLoading; }
        set
        {
            if (_isLoading == value) return;
            _isLoading = value;
            if (OnIsLoadingChange != null)
                OnIsLoadingChange?.Invoke(_isLoading);
        }
    }

    public delegate void OnIsLoadingChangeDelegate(bool newVal);
    public event OnIsLoadingChangeDelegate OnIsLoadingChange;

    //Ver si el registro fue exitoso
    private bool registroExitoso = false; 

    public bool GetRegistroExitoso()
    {
        return registroExitoso;
    }

    // Método para establecer registroExitoso desde fuera de la clase
    public void SetRegistroExitoso(bool value)
    {
        registroExitoso = value;
    }

    public bool IsRegistering { get; private set; }
    public bool goToLogin;
    GoogleSignInConfiguration conf;
    //Data actualizada del user logueado
    public User loggedUser = new User();

    //Patron singleton
    private static AuthManager _instance;
    public static AuthManager Instance
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("AuthManager Instance is null. Make sure it is initialized.");
            }
            return _instance;
        }
    }

    private void Awake()
    {
        // Singleton pattern
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        else
        {
            _instance = this;
            DontDestroyOnLoad(this.gameObject);
        }

        //Se chequea que todas las dependencias necesarias para firebase esten disponibles
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                LoginMessage = "No se pudo inicializar Firebase.";
                return;
            }
            dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
                InitializeFirebase();
            }
            else
            {
                Debug.LogError("Could not resolve all Firebase dependencies: " + dependencyStatus);
            }
        });
        conf = new GoogleSignInConfiguration
        {
            RequestIdToken = true,
            RequestEmail = true,
            RequestProfile = true,
            WebClientId = Constantes.GOOGLE_WEB_CLIENT_ID
        };
        #if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        GoogleSignIn.Configuration = conf;
#endif
    }

    void Start()
    {
        //si ya existia la preferencia guardada
        if (PlayerPrefs.HasKey("rememberMe"))
        {
            //se asigna a la variable
            SetRememberMe(PlayerPrefs.GetInt("rememberMe") == 1);
        }

        //se chequea que no haya un user logueado ya
        if (string.IsNullOrEmpty(loggedUser?.email))
            StartCoroutine(LoadLoggedUser());

    }

    private void InitializeFirebase()
    {
        //Se setean los objectos de authentication y firestore respectivamente
        auth = FirebaseAuth.DefaultInstance;
        db = FirebaseFirestore.DefaultInstance;
    }

    #region Helper_Functions

    /// <summary>
    /// Helper function que descarga la imagen de una <paramref name="mediaUrl"/> y la
    /// aplica a <paramref name="imageHolder"/>.
    /// </summary>
    /// <param name="mediaUrl"></param>
    /// <param name="imageHolder"></param>
    /// <returns></returns>
    IEnumerator DownloadImage(string mediaUrl, Image imageHolder)
    {
        if (mediaUrl == "" || mediaUrl == null) yield break;

        UnityWebRequest request = UnityWebRequestTexture.GetTexture(mediaUrl);
        yield return request.SendWebRequest();
        if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
            Debug.LogError(request.error);
        else
        {
            Texture2D webTexture = ((DownloadHandlerTexture)request.downloadHandler).texture as Texture2D;
            Sprite webSprite = SpriteFromTexture2D(webTexture);
            imageHolder.sprite = webSprite;
        }

        request.Dispose();
        request = null;
    }

    /// <summary>
    /// Helper function que recibe una <paramref name="texture"/> 2D y la devuelve en forma de sprite.
    /// </summary>
    /// <param name="texture"></param>
    /// <returns>Sprite de la textura 2D</returns>
    Sprite SpriteFromTexture2D(Texture2D texture)
    {
        return Sprite.Create(texture, new Rect(0.0f, 0.0f, texture.width, texture.height), Vector2.one * 0.5f);
    }
    
    /// <summary>
    /// Helper function que busca con una query el par <paramref name="key"/> : <paramref name="value"/> 
    /// en todos los users y devuelve si lo encuentra en uno o no.
    /// </summary>
    /// <param name="key"></param>
    /// <param name="value"></param>
    /// <param name="callback"></param>
    /// <returns>Callback en el que se recibira un bool true si el value es econtrado o false en caso contrario.</returns>
    IEnumerator GetAllValuesInDatabase(string email, Action<Dictionary<string, object>> callback)
    {
        profileReadFailed = false;
        var read = db.Collection(Constantes.COLLECTION_NAME).Document(auth.CurrentUser.UserId).GetSnapshotAsync();
        yield return new WaitUntil(() => read.IsCompleted);
        if (read.IsCanceled || read.IsFaulted)
        {
            profileReadFailed = true;
            LoginMessage = "No se pudo cargar el perfil. Comprueba tu conexión.";
            callback(new Dictionary<string, object>());
            yield break;
        }
        callback(read.Result.Exists ? read.Result.ToDictionary() : new Dictionary<string, object>());
    }

    private bool profileReadFailed;
    private static string ProfileValue(Dictionary<string, object> data, string key, string fallback = "") =>
        data.TryGetValue(key, out var value) && value != null ? value.ToString() : fallback;

    /// <summary>
    /// Corutina que espera para obtener los datos del user logueado y carga la escena de login data
    /// sin necesidad de que el usuario tenga que volver a llenar ningun campo. Requiere obtener la info
    /// de <paramref name="provider"/>.
    /// </summary>
    /// <param name="provider"></param>
    /// <returns></returns>
    IEnumerator LoadLoggedUser()
    {
        //se espera que auth y db esten inicializados
        yield return new WaitUntil(() => auth != null && db != null || !string.IsNullOrEmpty(LoginMessage));
        if (auth == null || db == null) yield break;
        //una vez inicializado, se chequea si ya existe unsa sesion previa(currentUser != null)
        //si no existe se termina la corutina
        if (auth.CurrentUser == null)
            yield break;

        IsLoading = true;

        Constantes.AuthProviders provider = Constantes.AuthProviders.Email;

        foreach (var profile in auth.CurrentUser.ProviderData)
        {
            if (profile.ProviderId == "google.com")
            {
                provider = Constantes.AuthProviders.Google;
                break;
            }
            provider = Constantes.AuthProviders.Email;
        }

                if (provider == Constantes.AuthProviders.Email)
        {
            //En el unico caso que puede elegirse no guardar el login es en el mail
            if (!rememberUser)
            {
                IsLoading = false;
                yield break;
            }

            //se obtienen los datos del user logueado de la db y se los gaurda en "loggedUser"
            yield return StartCoroutine(GetAllValuesInDatabase(auth.CurrentUser.Email, userData =>
            {
                loggedUser.uid = auth.CurrentUser.UserId;
                loggedUser.email = auth.CurrentUser.Email ?? "";
                loggedUser.fullName = (userData.TryGetValue("fullName", out object fullNameValue) ? fullNameValue?.ToString() ?? "" : "");
                loggedUser.edad = (userData.TryGetValue("edad", out object edadValue) ? edadValue?.ToString() ?? "" : "");
                loggedUser.genero = (userData.TryGetValue("genero", out object generoValue) ? generoValue?.ToString() ?? "" : "");
                loggedUser.usuarioUTPL = (userData.TryGetValue("usuarioUTPL", out object usuarioUTPLValue) ? usuarioUTPLValue?.ToString() ?? "" : "");
                loggedUser.ciudad = (userData.TryGetValue("ciudad", out object ciudadValue) ? ciudadValue?.ToString() ?? "" : "");
                loggedUser.provider = provider;
                
                //ya que photoUrl puede estar o no se hace de esta manera
                string photoUrl;
                if (userData.TryGetValue("photoUrl", out object tempPhotoUrl))
                {
                    photoUrl = tempPhotoUrl as string;
                    loggedUser.photoUrl = photoUrl;
                    // Si no se puede convertir a string, photoUrl será null o vacío.
                }
                else
                {
                    // No se encontró la clave "photoUrl" en el diccionario.
                    // Puedes manejarlo según tus necesidades.
                    photoUrl = null; // O asigna un valor predeterminado.
                }

            }));
            if (!profileReadFailed) SceneManager.LoadScene((int)Constantes.LoginScenes.Home);
        }
        else if (provider == Constantes.AuthProviders.Google)
        {
            User = auth.CurrentUser;
            yield return StartCoroutine(GetAllValuesInDatabase(User.Email, data =>
            {
                loggedUser = new User
                {
                    uid = User.UserId, email = User.Email, provider = provider,
                    fullName = data.TryGetValue("fullName", out var name) ? name?.ToString() ?? "" : User.DisplayName ?? "",
                    photoUrl = User.PhotoUrl?.ToString() ?? "",
                    edad = data.TryGetValue("edad", out var age) ? age?.ToString() ?? "" : "",
                    genero = data.TryGetValue("genero", out var gender) ? gender?.ToString() ?? "" : "",
                    ciudad = data.TryGetValue("ciudad", out var city) ? city?.ToString() ?? "" : "",
                    usuarioUTPL = data.TryGetValue("usuarioUTPL", out var utpl) ? utpl?.ToString() ?? "" : ""
                };
            }));
            if (!profileReadFailed) SceneManager.LoadScene((int)Constantes.LoginScenes.Home);
        }
        IsLoading = false;
    }

    /// <summary>
    /// Funcion que recibe los datos de un usuario logueado y los guarda/actualiza
    /// en la DB.
    /// </summary>
    /// <param name="_email"></param>
    /// <param name="_username"></param>
    /// <param name="_fullName"></param>
    IEnumerator SaveUserProfile(string email, string fullName, string photoUrl, string edad,
        string genero, string ciudad, string usuarioUTPL, Action<bool> callback)
    {
        var data = new Dictionary<string, object>
        {
            { "email", email ?? "" }, { "fullName", fullName ?? "" },
            { "photoUrl", photoUrl ?? "" }, { "edad", edad ?? "" },
            { "genero", genero ?? "" }, { "ciudad", ciudad ?? "" },
            { "usuarioUTPL", usuarioUTPL ?? "" }
        };
        var save = db.Collection(Constantes.COLLECTION_NAME).Document(User.UserId).SetAsync(data, SetOptions.MergeAll);
        yield return new WaitUntil(() => save.IsCompleted);
        bool success = !save.IsCanceled && !save.IsFaulted;
        if (!success)
        {
            RegisterMessage = "No se pudo guardar el perfil. Comprueba tu conexión.";
            LoginMessage = RegisterMessage;
        }
        callback(success);
    }

    #endregion

    #region Email_Login
    void EmailLogin(string email, string password)
    {
        if (IsLoading) return;
        if (auth == null || db == null) { LoginMessage = "Espera a que Firebase termine de inicializarse."; return; }
        IsLoading = true;
        StartCoroutine(SignInFirebase(Constantes.AuthProviders.Email, _email: email, _password: password));
    }

    /// <summary>
    /// Chequea si es un mail o un username y devuelve el mail correspondiente
    /// al caso, o un string vacio si no se encuentra mail para el username
    /// </summary>
    /// <param name="possible_email">El posible mail o username</param>
    /// <param name="callback">Callback en el que se recibira el mail correcto si es posible o un string vacio</param>
    /// <returns>Callback en el que se recibira el mail correcto si es posible o un string vacio</returns>
    #endregion

    #region Email_Registration
    /// <summary>
    /// Crea el usuario y lo agrega a la DB.
    /// </summary>
    /// <param name="_email"></param>
    /// <param name="_password"></param>
    /// <param name="_username"></param>
    /// <param name="_fullName"></param>
    /// <returns></returns>
    private IEnumerator Register(string _email, string _password, string _fullName, string _edad, string _genero, string _ciudad, string _usuarioUTPL)
    {
        IsLoading = true;

        //Se crea al usuario con la funcion CreateUser de Firebase
        var RegisterTask = auth.CreateUserWithEmailAndPasswordAsync(_email, _password);
        //Se espera hasta que termine la accion asincrona
        yield return new WaitUntil(() => RegisterTask.IsCompleted);        

        if (RegisterTask.Exception != null)
        {
            //Si hay errores se los maneja
            Debug.LogWarning(message: $"Failed to register task with {RegisterTask.Exception}");
            
            //Parseo del error
            FirebaseException firebaseEx = RegisterTask.Exception.GetBaseException() as FirebaseException;
            AuthError errorCode = (AuthError)firebaseEx.ErrorCode;

            string message = "El Registro Fallo!";
            switch (errorCode)
            {
                case AuthError.WeakPassword:
                    message = "Contraseña Debil";
                    break;
                case AuthError.EmailAlreadyInUse:
                    message = "Email Ya Registrado";
                    break;
                case AuthError.AccountExistsWithDifferentCredentials:
                    message = "Email ya registrado";
                    break;
            }
            //se muestra el mensaje correspondiente
            RegisterMessage = message;
        }
        else
        {
            //Usuario creado con exito y almacenado en User
            User = RegisterTask.Result.User;

            if (User != null)
            {
                //Crea un user profile y setea su username
                UserProfile profile = new UserProfile { DisplayName = _email };

                //Call the Firebase auth update user profile function passing the profile with the username
                //Actualiza el user con el nuevo profile usando la funcion Update de Firebase
                var ProfileTask = User.UpdateUserProfileAsync(profile);

                //Se espera a que termine el update asincrono
                yield return new WaitUntil(() => ProfileTask.IsCompleted);

                if (ProfileTask.Exception != null)
                {
                    //Si hay errores se los maneja
                    Debug.LogWarning(message: $"Failed to register task with {ProfileTask.Exception}");
                    //Parseo del error
                    FirebaseException firebaseEx = ProfileTask.Exception.GetBaseException() as FirebaseException;
                    AuthError errorCode = (AuthError)firebaseEx.ErrorCode;
                    //se alerta al usuario
                    RegisterMessage = "El Set del Username Fallo!";
                }
                else
                {
                    //Username seteado
                    RegisterMessage= "";
                    //Guarda los datos del usuario en la DB
                    
                    if (User != null)
                    {
                        // Usuario creado con éxito y almacenado en User
                        AuthResult authResult = RegisterTask.Result;
                        User = authResult.User;

                        // Obtener el UID del usuario
                        string uid = User.UserId;

                        // Llamar a setUserByUID para guardar la información del usuario en Firestore
                        yield return StartCoroutine(SaveUserProfile(_email, _fullName, "", _edad, _genero, _ciudad, _usuarioUTPL, saved => SetRegistroExitoso(saved)));
                    }
                }
            }
        }
        IsLoading = false;
        //si el user no es null el registro se completo correctamente
        if (User != null)
            SetGoToLogin(true);
    }
    #endregion

    #region Google_Login
    void GoogleLogin()
    {
        if (IsLoading) return;
        if (auth == null || db == null) { LoginMessage = "Espera a que Firebase termine de inicializarse."; return; }
#if UNITY_EDITOR || (!UNITY_ANDROID && !UNITY_IOS)
        LoginMessage = "Prueba el acceso con Google en un dispositivo Android o iOS.";
        return;
#else
        GoogleSignIn.Configuration = conf;
        IsLoading = true;
        var signIn = GoogleSignIn.DefaultInstance.SignIn().ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
            {
                IsLoading = false;
                LoginMessage = "Acceso con Google cancelado.";
                return;
            }
            if (task.IsFaulted)
            {
                IsLoading = false;
                LoginMessage = "No se pudo iniciar sesión con Google.";
                return;
            }
            StartCoroutine(SignInFirebase(Constantes.AuthProviders.Google, googleIdToken: task.Result.IdToken));
        });
#endif
    }

    #endregion

    #region Buttons
    public void EmailLoginButton(string email, string password) => EmailLogin(email, password);
    public void GoogleLoginButton() => GoogleLogin();
    public void RegisterButton(string _email, string _password, string _fullName, string _edad, string _genero, string _ciudad, string _usuarioUTPL)
    {
        
        if (IsLoading || IsRegistering) return;
        SetRegistroExitoso(false);
        RegisterMessage = "";
        IsRegistering = true;
        IsLoading = true;
        StartCoroutine(RegisterWithCleanup(_email, _password, _fullName, _edad, _genero, _ciudad, _usuarioUTPL));

    }
    IEnumerator RegisterWithCleanup(string email, string password, string fullName, string edad,
        string genero, string ciudad, string usuarioUTPL)
    {
        try
        {
            yield return new WaitUntil(() => auth != null && db != null || !string.IsNullOrEmpty(LoginMessage));
            if (auth == null || db == null) { RegisterMessage = LoginMessage; yield break; }
            yield return Register(email, password, fullName, edad, genero, ciudad, usuarioUTPL);
        }
        finally { IsRegistering = false; IsLoading = false; }
    }

    public void LogOut()
    {
        //Cierra la sesion
        #if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        if (loggedUser?.provider == Constantes.AuthProviders.Google) GoogleSignIn.DefaultInstance.SignOut();
#endif
        auth?.SignOut();
        //se limpia el loggeduser
        loggedUser = new User();
        User = null;
        //elimina la preferencia(para evitar saltear el login luego)
        PlayerPrefs.SetInt("rememberMe", 0);
        //actualiza el valor en el manager local
        SetRememberMe(false);
        //para que al ir al mainMenu se vea el login
        SetGoToLogin(true);
        //devuelve el user al main menu
        SceneManager.LoadScene((int)Constantes.LoginScenes.mainMenu);
    }
    public void SetRememberMe(bool value) => rememberUser = value;

    public void SetGoToLogin(bool value) => goToLogin = value;

    #endregion


    /// <summary>
    /// Funcion para iniciar sesion con Firebase, requiere aclarar un <paramref name="provider"/> y la
    /// credencial correspondiente para el inicio de sesion con dicho provider
    /// </summary>
    /// <param name="provider"></param>
    /// <param name="accessToken"></param>
    /// <param name="googleIdToken"></param>
    /// <param name="_email"></param>
    /// <param name="_password"></param>
    //private IEnumerator SignInFirebase(Constantes.AuthProviders provider, AccessToken accessToken = null, string googleIdToken = null, string _email = null, string _password = null)
    private IEnumerator SignInFirebase(Constantes.AuthProviders provider, string googleIdToken = null, string _email = null, string _password = null)
    {
        //se crea una credencial vacia
        Credential credential = null;
        //se hace un switch en base al provider para asignar la credencial correspondiente
        switch (provider)
        {
            case Constantes.AuthProviders.Email:
                credential = EmailAuthProvider.GetCredential(_email, _password);
                break;
            case Constantes.AuthProviders.Google:
                credential = GoogleAuthProvider.GetCredential(googleIdToken, null);
                break;
            default:
                Debug.LogError("Provider No Encontrado");
                break;
        }

        if (credential == null) yield break;

        //inicio el loading(por si no se inicio dentro del metodo del provider correspondiente)
        IsLoading = true;

        //flag para saber si el login fue o no exitoso
        bool loginSucess = false;
        
        Dictionary<string, object> newUser = new Dictionary<string, object>();
        
        //Se inicia sesion con la credencial obtenida
        var authProcess = auth.SignInWithCredentialAsync(credential).ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
            {
                Debug.LogError("SignInWithCredentialAsync fue cancelado.");
                return;
            }

            if (task.IsFaulted)
            {
                Debug.LogError("SignInWithCredentialAsync encountered an error: " + task.Exception);
                FirebaseException firebaseEx = task.Exception.GetBaseException() as FirebaseException;
                AuthError errorCode = (AuthError)firebaseEx.ErrorCode;

                string message = "Login Failed!";
                switch (errorCode)
                {
                    case AuthError.AccountExistsWithDifferentCredentials:
                        message = "Email ya utilizado";
                        break;
                    case AuthError.WrongPassword:
                        message = "Contraseña Incorrecta";
                        break;
                    case AuthError.UserNotFound:
                        message = "No existe la cuenta";
                        break;
                }
                LoginMessage = message;
            }
            else
            {
                loginSucess = true;
                //User is now logged in
                //Now get the result
                User = task.Result;
                foreach (IUserInfo profile in User.ProviderData)
                {
                    // ProviderId: Id of the provider (ex: google.com)
                    // UserId: UID specific to the provider

                    // caso de provider == Facebook o Google
                    if(provider != Constantes.AuthProviders.Email)
                    {
                        // tomo como "username" el mail de la red social
                        newUser.Add("username", profile.Email);
                        // displayName es el nombre completo en las redes sociales
                        newUser.Add("fullName", profile.DisplayName);
                    }
                    else
                    {
                        // en el caso del provider == Email el displayName es el username
                        newUser.Add("username", profile.DisplayName);                        
                    }
                    
                    newUser.Add("email", profile.Email);

                    //el break para salir en la primer iteracion(ya que en la siguiente toma el provider que se uso
                    //la ultima vez al iniciar sesion)
                    break;
                }
            }
        });
        
        yield return new WaitUntil(() => authProcess.IsCompleted);

        if(loginSucess)
        {
            Dictionary<string, object> data = null;
            yield return GetAllValuesInDatabase(User.Email, value => data = value);
            if (profileReadFailed) { IsLoading = false; yield break; }
            loggedUser = new User
            {
                uid = User.UserId, email = User.Email ?? "",
                fullName = ProfileValue(data, "fullName", User.DisplayName ?? ""),
                photoUrl = ProfileValue(data, "photoUrl", User.PhotoUrl?.ToString() ?? ""),
                edad = ProfileValue(data, "edad"), genero = ProfileValue(data, "genero"),
                ciudad = ProfileValue(data, "ciudad"), usuarioUTPL = ProfileValue(data, "usuarioUTPL"),
                provider = provider
            };

            // Agrego datos del login a la DB en caso de redes sociales
            bool saved = false;
            yield return StartCoroutine(SaveUserProfile(loggedUser.email, loggedUser.fullName, loggedUser.photoUrl, loggedUser.edad, loggedUser.genero, loggedUser.ciudad, loggedUser.usuarioUTPL, success => saved = success));
            if (saved) SceneManager.LoadScene((int)Constantes.LoginScenes.Home);
        }
        IsLoading = false;
    }   

    #region Public Data Getters
    public User GetLoggedInUser() => loggedUser;
    public void SetLoggedUserProfilePic(string url, Image image) 
    { 
            StartCoroutine(DownloadImage(url, image)); 
    }

    #endregion

    void OnApplicationQuit()
    {
        //por defecto solo en el caso del email se tiene en cuenta el "rememberMe" en redes sociales es true siempre
        if (!rememberUser && loggedUser?.provider == Constantes.AuthProviders.Email)
            auth?.SignOut();
    }

    // Método para borrar la cuenta del usuario
    public void DeleteAccount()
    {
        FirebaseUser user = auth.CurrentUser;
        if (user != null)
        {
            // Eliminar usuario de la autenticación de Firebase
            user.DeleteAsync().ContinueWithOnMainThread(task =>
            {
                if (task.IsCanceled || task.IsFaulted)
                {
                    Debug.LogError("Error al eliminar la cuenta de usuario: " + task.Exception);
                    return;
                }

                Debug.Log("Cuenta de usuario eliminada exitosamente de la autenticación de Firebase.");

                // Eliminar datos de usuario de Firestore Database
                string uid = user.UserId;
                DocumentReference userRef = db.Collection(Constantes.COLLECTION_NAME).Document(uid);
                userRef.DeleteAsync().ContinueWithOnMainThread(deleteTask =>
                {
                    if (deleteTask.IsCanceled || deleteTask.IsFaulted)
                    {
                        Debug.LogError("Error al eliminar los datos del usuario de Firestore: " + deleteTask.Exception);
                        return;
                    }

                    Debug.Log("Datos del usuario eliminados exitosamente de Firestore.");

                });
            });
        }
        else
        {
            Debug.LogWarning("No hay ningún usuario autenticado para eliminar.");
        }
    }

}
