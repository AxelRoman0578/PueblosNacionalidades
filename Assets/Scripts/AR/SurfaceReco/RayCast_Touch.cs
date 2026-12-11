using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using UnityEngine.EventSystems;
public class RayCast_Touch : MonoBehaviour
{
    public string zonename;
    public string zonename2;
    private GameObjectManager gameObjectManager;

    public static string Seleccionado;
    private Dictionary<string, int> costaIndices = new Dictionary<string, int>
    {
        { "AFROECUATORIANOS", 0 }, { "AWÁ", 2 }, { "CHACHI", 4 },
        { "ÉPERA", 6 }, { "HUANCAVILCA", 8 }, { "MANTA", 10 },
        { "MONTUBIO", 12 }, { "TSA'CHILA", 14 }
    };
    private Dictionary<string, int> sierraIndices = new Dictionary<string, int>
    {
        { "CHIBULEO", 0 }, { "KAÑARI", 2 }, { "KARANKI", 4 }, { "KAYAMBI", 6 },
        { "KISAPINCHA", 8 }, { "KITUKARA", 10 }, { "NATABUELA", 12 }, { "OTAVALO", 14 },
        { "PANZALEO", 16 }, { "PASTOS", 18 }, { "PURUHÁ", 20 }, { "SALASAKA", 22 },
        { "SARAGURO", 24 }, { "TOMABELA", 26 }, { "WARANKA", 28 }
    };
    private Dictionary<string, int> amazoniaIndices = new Dictionary<string, int>
    {
        { "ACHUAR", 0 }, { "ANDOA", 2 }, { "AI'COFAN", 4 }, { "KICHWA", 6 },
        { "SECOYA", 8 }, { "SHIWIAR", 10 }, { "SHUAR", 12 }, { "SIONA", 14 },
        { "WAORANI", 16 }, { "ZÁPARA", 18 }
    };
    
    private int genderIndex = 0;

    private void Start()
    {
        gameObjectManager = GameObjectManager.Instance;
    }

    public void CambiarGenero(string direccion)
    {
        direccion = zonename2;

        if (costaIndices.ContainsKey(direccion))
        {
            ToggleCharacterList(gameObjectManager.objetosCosta, costaIndices[direccion]);
            costaIndices[direccion] = (costaIndices[direccion] % 2 == 0) ? costaIndices[direccion] + 1 : costaIndices[direccion] - 1;
        }
        else if (sierraIndices.ContainsKey(direccion))
        {
            ToggleCharacterList(gameObjectManager.objetosSierra, sierraIndices[direccion]);
            sierraIndices[direccion] = (sierraIndices[direccion] % 2 == 0) ? sierraIndices[direccion] + 1 : sierraIndices[direccion] - 1;
        }
        else if (amazoniaIndices.ContainsKey(direccion))
        {
            ToggleCharacterList(gameObjectManager.objetosAmazonia, amazoniaIndices[direccion]);
            amazoniaIndices[direccion] = (amazoniaIndices[direccion] % 2 == 0) ? amazoniaIndices[direccion] + 1 : amazoniaIndices[direccion] - 1;
        }

        genderIndex = 1 - genderIndex;
    }

    private void ToggleCharacterList(GameObject[] characterList, int index)
    {
        if (index >= 0 && index < characterList.Length)
        {
            if (index % 2 == 0)
            {
                characterList[index].SetActive(false); 
                if (index + 1 < characterList.Length)
                {
                    characterList[index + 1].SetActive(true); 
                }
            }
            else
            {
                characterList[index].SetActive(false); 
                if (index - 1 >= 0)
                {
                    characterList[index - 1].SetActive(true); 
                }
            }
        }
    }
    
    public void Show_Regions()
    {
        gameObjectManager.Costa.SetActive(true);
        gameObjectManager.Sierra.SetActive(true);
        gameObjectManager.Amazonia.SetActive(true);
        gameObjectManager.Marcadores_Costa.SetActive(false);
        gameObjectManager.Marcadores_Sierra.SetActive(false);
        gameObjectManager.Marcadores_Amazonia.SetActive(false);
        gameObjectManager.Boton_ShowCosta.SetActive(false);
        gameObjectManager.Boton_ShowSierra.SetActive(false);
        gameObjectManager.Boton_ShowAmazonia.SetActive(false);
    }

    public void PlayAnimation()
    {
        Animator[] animators = FindObjectsByType<Animator>(FindObjectsSortMode.None);
        foreach (Animator animator in animators)
        {
            animator.Play("saludo");
        }
    }

    // Keep the method name serialized in existing scene button events.
    public void PlayAnimationSaludo() => PlayAnimation();

    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private Sprite[] buttonSpritesGender;
    [SerializeField] private Image targetButtonGender;
    public void ChangeSpriteGender()
    {
        targetButtonGender.sprite = targetButtonGender.sprite == buttonSpritesGender[0] ? buttonSpritesGender[1] : buttonSpritesGender[0];
    }

    // SCRIPT PARA CAMBIAR EL COLOR EL FONDO DEL TITULO DE ACUERDO AL PUEBLO O NACIONALIDAD
    [SerializeField] private Sprite[] buttonSpritesTitle;
    [SerializeField] private Image targetButtonTitle;
    public void ChangeSpriteTitle(int flag)
    {
        if (flag >= 0 && flag < buttonSpritesTitle.Length)
        {
            targetButtonTitle.sprite = buttonSpritesTitle[flag];
        }
    }

    private void SelectRegion(string region, string texto, GameObject[] objetos, int index)
    {
        zonename2 = zonename;
        ChangeSpriteTitle(region == "Costa" ? 0 : region == "Sierra" ? 1 : 2);
        _text.text = texto;
        gameObjectManager.Identified_TargetName.text = zonename;
        Seleccionado = zonename;
        gameObjectManager.Boton_ShowRegions.SetActive(false);

        switch (region)
        {
            case "Costa":
                gameObjectManager.Costa.SetActive(false);
                gameObjectManager.Marcadores_Costa.SetActive(false);
                gameObjectManager.Boton_ShowCosta.SetActive(true);
                break;
            case "Sierra":
                gameObjectManager.Sierra.SetActive(false);
                gameObjectManager.Marcadores_Sierra.SetActive(false);
                gameObjectManager.Boton_ShowSierra.SetActive(true);
                break;
            case "Amazonia":
                gameObjectManager.Amazonia.SetActive(false);
                gameObjectManager.Marcadores_Amazonia.SetActive(false);
                gameObjectManager.Boton_ShowAmazonia.SetActive(true);
                break;
        }

        if (index < objetos.Length)
        {
            objetos[index].SetActive(true);
        }
    }

    private void Update()
    {
        if (Input.touchCount == 0 && Input.GetMouseButtonUp(0) &&
            (!EventSystem.current || !EventSystem.current.IsPointerOverGameObject()))
        {
            HandleTouch(Camera.main.ScreenPointToRay(Input.mousePosition));
        }

        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Ended &&
                (!EventSystem.current || !EventSystem.current.IsPointerOverGameObject(touch.fingerId)))
            {
                HandleTouch(Camera.main.ScreenPointToRay(touch.position));
            }
        }
    }

    private void HandleTouch(Ray ray)
    {
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            zonename = hit.transform.name;
            Seleccionado = zonename;

            switch (zonename)
            {
                case "Amazonia":
                    gameObjectManager.Identified_TargetName.text = "AMAZONÍA";
                    gameObjectManager.Costa.SetActive(false);
                    gameObjectManager.Sierra.SetActive(false);
                    gameObjectManager.Marcadores_Amazonia.SetActive(true);
                    break;
                case "Costa":
                    gameObjectManager.Identified_TargetName.text = "COSTA";
                    gameObjectManager.Amazonia.SetActive(false);
                    gameObjectManager.Sierra.SetActive(false);
                    gameObjectManager.Marcadores_Costa.SetActive(true);
                    break;
                case "Sierra":
                    gameObjectManager.Identified_TargetName.text = "SIERRA";
                    gameObjectManager.Costa.SetActive(false);
                    gameObjectManager.Amazonia.SetActive(false);
                    gameObjectManager.Marcadores_Sierra.SetActive(true);
                    break;
                default:
                    HandleRegionSelection();
                    break;
            }
        }
    }

    private void HandleRegionSelection()
    {
        if (costaIndices.ContainsKey(zonename))
        {
            SelectRegion("Costa", GetTexto(zonename), gameObjectManager.objetosCosta, costaIndices[zonename]);
        }
        else if (sierraIndices.ContainsKey(zonename))
        {
            SelectRegion("Sierra", GetTexto(zonename), gameObjectManager.objetosSierra, sierraIndices[zonename]);
        }
        else if (amazoniaIndices.ContainsKey(zonename))
        {
            SelectRegion("Amazonia", GetTexto(zonename), gameObjectManager.objetosAmazonia, amazoniaIndices[zonename]);
        }
    }

    private string GetTexto(string name)
    {
        return name switch
        {
            "AFROECUATORIANOS" => TextosVestimenta.AFROECUATORIANOS,
            "AWÁ" => TextosVestimenta.AWÁ,
            "CHACHI" => TextosVestimenta.CHACHI,
            "ÉPERA" => TextosVestimenta.EPERA,
            "HUANCAVILCA" => TextosVestimenta.HUANCAVILCA,
            "MANTA" => TextosVestimenta.MANTA,
            "MONTUBIO" => TextosVestimenta.MONTUBIO,
            "TSA'CHILA" => TextosVestimenta.TSA_CHILA,
            "CHIBULEO" => TextosVestimenta.CHIBULEO,
            "KAÑARI" => TextosVestimenta.KAÑARI,
            "KARANKI" => TextosVestimenta.KARANKI,
            "KAYAMBI" => TextosVestimenta.KAYAMBI,
            "KISAPINCHA" => TextosVestimenta.KISAPINCHA,
            "KITUKARA" => TextosVestimenta.KITUKARA,
            "NATABUELA" => TextosVestimenta.NATABUELA,
            "OTAVALO" => TextosVestimenta.OTAVALO,
            "PANZALEO" => TextosVestimenta.PANZALEO,
            "PASTOS" => TextosVestimenta.PASTOS,
            "PURUHÁ" => TextosVestimenta.PURUHÁ,
            "SALASAKA" => TextosVestimenta.SALASAKA,
            "SARAGURO" => TextosVestimenta.SARAGURO,
            "TOMABELA" => TextosVestimenta.TOMABELA,
            "WARANKA" => TextosVestimenta.WARANKA,
            "ACHUAR" => TextosVestimenta.ACHUAR,
            "ANDOA" => TextosVestimenta.ANDOA,
            "AI'COFAN" => TextosVestimenta.AI_COFAN,
            "KICHWA" => TextosVestimenta.KICHWA,
            "SECOYA" => TextosVestimenta.SECOYA,
            "SHIWIAR" => TextosVestimenta.SHIWIAR,
            "SHUAR" => TextosVestimenta.SHUAR,
            "SIONA" => TextosVestimenta.SIONA,
            "WAORANI" => TextosVestimenta.WAORANI,
            "ZÁPARA" => TextosVestimenta.ZÁPARA,
            _ => string.Empty,
        };
    }
  

}
