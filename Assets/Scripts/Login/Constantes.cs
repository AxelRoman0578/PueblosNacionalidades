public class Constantes
{
    public const string COLLECTION_NAME = "users";
    // Copy this value from the google-service.json file.
    // oauth_client with type == 3
    public const string GOOGLE_WEB_CLIENT_ID = "553763929388-44lmg3cvjeuerqb4ftrt74doqgrn5248.apps.googleusercontent.com";
    //escenas relacionadas SOLO al login o authentication
    public enum LoginScenes
    {
        SC,
        start,
        mainMenu,
        Home
    }
    public enum AuthProviders
    {
        Empty,
        Email,
        Google,
        Facebook
    }

}
