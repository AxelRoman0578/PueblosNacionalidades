using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Audio_Manager : MonoBehaviour
{
    public Dictionary<string, AudioSource[]> audioDictionary = new Dictionary<string, AudioSource[]>();

    private string[] afroKeys = { "AfroOrg", "AfroSub", "AfroVes", "AfroViv" };
    private string[] awaKeys = { "AwaOrg", "AwaSub", "AwaVes", "AwaViv" };
    private string[] chachiKeys = { "ChachiOrg", "ChachiSub", "ChachiVes", "ChachiViv" };
    private string[] eperaKeys = { "EperaOrg", "EperaSub", "EperaVes", "EperaViv" };
    private string[] huancavilcaKeys = { "HuancavilcaOrg", "HuancavilcaSub", "HuancavilcaVes", "HuancavilcaViv" };
    private string[] mantaKeys = { "MantaOrg", "MantaSub", "MantaVes", "MantaViv" };
    private string[] montubioKeys = { "MontubioOrg", "MontubioSub", "MontubioVes", "MontubioViv" };
    private string[] tsachilaKeys = { "TsachilaOrg", "TsachilaSub", "TsachilaVes", "TsachilaViv" };
    private string[] chibuleoKeys = { "ChibuleoOrg", "ChibuleoSub", "ChibuleoVes", "ChibuleoViv" };
    private string[] kanariKeys = { "KanariOrg", "KanariSub", "KanariVes", "KanariViv" };
    private string[] karankiKeys = { "KarankiOrg", "KarankiSub", "KarankiVes", "KarankiViv" };
    private string[] kayambiKeys = { "KayambiOrg", "KayambiSub", "KayambiVes", "KayambiViv" };
    private string[] kisapinchaKeys = { "KisapinchaOrg", "KisapinchaSub", "KisapinchaVes", "KisapinchaViv" };
    private string[] kitukaraKeys = { "KitukaraOrg", "KitukaraSub", "KitukaraVes", "KitukaraViv" };
    private string[] natabuelaKeys = { "NatabuelaOrg", "NatabuelaSub", "NatabuelaVes", "NatabuelaViv" };
    private string[] otavaloKeys = { "OtavaloOrg", "OtavaloSub", "OtavaloVes", "OtavaloViv" };
    private string[] panzaleoKeys = { "PanzaleoOrg", "PanzaleoSub", "PanzaleoVes", "PanzaleoViv" };
    private string[] pastosKeys = { "PastosOrg", "PastosSub", "PastosVes", "PastosViv" };
    private string[] puruhaKeys = { "PuruhaOrg", "PuruhaSub", "PuruhaVes", "PuruhaViv" };
    private string[] salasakaKeys = { "SalasakaOrg", "SalasakaSub", "SalasakaVes", "SalasakaViv" };
    private string[] saraguroKeys = { "SaraguroOrg", "SaraguroSub", "SaraguroVes", "SaraguroViv" };
    private string[] tomabelaKeys = { "TomabelaOrg", "TomabelaSub", "TomabelaVes", "TomabelaViv" };
    private string[] warankaKeys = { "WarankaOrg", "WarankaSub", "WarankaVes", "WarankaViv" };
    private string[] achuarKeys = { "AchuarOrg", "AchuarSub", "AchuarVes", "AchuarViv" };
    private string[] andoaKeys = { "AndoaOrg", "AndoaSub", "AndoaVes", "AndoaViv" };
    private string[] aicofanKeys = { "AicofanOrg", "AicofanSub", "AicofanVes", "AicofanViv" };
    private string[] kichwaKeys = { "KichwaOrg", "KichwaSub", "KichwaVes", "KichwaViv" };
    private string[] secoyaKeys = { "SecoyaOrg", "SecoyaSub", "SecoyaVes", "SecoyaViv" };
    private string[] shiwiarKeys = { "ShiwiarOrg", "ShiwiarSub", "ShiwiarVes", "ShiwiarViv" };
    private string[] shuarKeys = { "ShuarOrg", "ShuarSub", "ShuarVes", "ShuarViv" };
    private string[] sionaKeys = { "SionaOrg", "SionaSub", "SionaVes", "SionaViv" };
    private string[] waoraniKeys = { "WaoraniOrg", "WaoraniSub", "WaoraniVes", "WaoraniViv" };
    private string[] zaparaKeys = { "ZaparaOrg", "ZaparaSub", "ZaparaVes", "ZaparaViv" };

    private static Audio_Manager _instance;
     public static Audio_Manager Instance
    {
        get
        {
            if (_instance == null)
            {
                // Busca la instancia existente en la escena
                _instance = FindFirstObjectByType<Audio_Manager>();

                // Si no se encuentra, crea un nuevo GameObject y agrega el componente Audio_Manager
                if (_instance == null)
                {
                    GameObject managerObject = new GameObject("Audio_Manager");
                    _instance = managerObject.AddComponent<Audio_Manager>();
                }
            }
            return _instance;
        }
    }
    private void Awake()
    {
        if (_instance != null && _instance != this) { Destroy(gameObject); return; }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private bool loading, loaded;
    public IEnumerator PopulateAudioDictionary()
    {
        if (loading || loaded) yield break;
        loading = true;
        try
        {
        yield return LoadAudioClipsAsync("AFROECUATORIANOS", afroKeys);
        yield return LoadAudioClipsAsync("AWÁ", awaKeys);
        yield return LoadAudioClipsAsync("CHACHI", chachiKeys);
        yield return LoadAudioClipsAsync("ÉPERA", eperaKeys);
        yield return LoadAudioClipsAsync("HUANCAVILCA", huancavilcaKeys);
        yield return LoadAudioClipsAsync("MANTA", mantaKeys);
        yield return LoadAudioClipsAsync("MONTUBIO", montubioKeys);
        yield return LoadAudioClipsAsync("TSA'CHILA", tsachilaKeys);
        yield return LoadAudioClipsAsync("CHIBULEO", chibuleoKeys);
        yield return LoadAudioClipsAsync("KAÑARI", kanariKeys);
        yield return LoadAudioClipsAsync("KARANKI", karankiKeys);
        yield return LoadAudioClipsAsync("KAYAMBI", kayambiKeys);
        yield return LoadAudioClipsAsync("KISAPINCHA", kisapinchaKeys);
        yield return LoadAudioClipsAsync("KITUKARA", kitukaraKeys);
        yield return LoadAudioClipsAsync("NATABUELA", natabuelaKeys);
        yield return LoadAudioClipsAsync("OTAVALO", otavaloKeys);
        yield return LoadAudioClipsAsync("PANZALEO", panzaleoKeys);
        yield return LoadAudioClipsAsync("PASTOS", pastosKeys);
        yield return LoadAudioClipsAsync("PURUHÁ", puruhaKeys);
        yield return LoadAudioClipsAsync("SALASAKA", salasakaKeys);
        yield return LoadAudioClipsAsync("SARAGURO", saraguroKeys);
        yield return LoadAudioClipsAsync("TOMABELA", tomabelaKeys);
        yield return LoadAudioClipsAsync("WARANKA", warankaKeys);
        yield return LoadAudioClipsAsync("ACHUAR", achuarKeys);
        yield return LoadAudioClipsAsync("ANDOA", andoaKeys);
        yield return LoadAudioClipsAsync("AI'COFAN", aicofanKeys);
        yield return LoadAudioClipsAsync("KICHWA", kichwaKeys);
        yield return LoadAudioClipsAsync("SECOYA", secoyaKeys);
        yield return LoadAudioClipsAsync("SHIWIAR", shiwiarKeys);
        yield return LoadAudioClipsAsync("SHUAR", shuarKeys);    
        yield return LoadAudioClipsAsync("SIONA", sionaKeys);
        yield return LoadAudioClipsAsync("WAORANI", waoraniKeys);
        yield return LoadAudioClipsAsync("ZÁPARA", zaparaKeys);
        loaded = true;
        }
        finally { loading = false; }
    }

    private IEnumerator LoadAudioClipsAsync(string key, string[] clipNames)
    {
        List<AudioSource> loadedAudios = new List<AudioSource>();
        foreach (string clipName in clipNames)
        {
            ResourceRequest request = Resources.LoadAsync<AudioClip>("StreamingAssets/" + clipName);
            yield return request;

            AudioClip clip = request.asset as AudioClip;
            if (clip != null)
            {
                AudioSource audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.clip = clip;
                audioSource.playOnAwake = false;
                loadedAudios.Add(audioSource);
            }
            else
            {
                loadedAudios.Add(null);
                Debug.LogWarning("Failed to load audio clip: " + clipName); // Añadir esta línea
            }
        }
        audioDictionary[key] = loadedAudios.ToArray();
    }


}
