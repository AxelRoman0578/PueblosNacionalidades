using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangeCharacters : MonoBehaviour
{
    // Sprite para el botón de género
    [Header("Para cambiar sprite de boton de mujer")]
    [SerializeField] private Sprite buttonSpritesGender;
    [SerializeField] private Image targetButtonGender;

    // Referencia a GameObjectManager
    private GameObjectManager gameObjectManager;

    void Start()
    {
        // Obtener la instancia del GameObjectManager
        gameObjectManager = GameObjectManager.Instance;
    }

    // Método para cambiar el sprite del botón de género
    public void ChangeSpriteGender()
    {
        targetButtonGender.sprite = buttonSpritesGender;
    }

    // Método para mostrar el botón de regresar a las regiones
    public void ShowBoton_ShowRegions()
    {
        gameObjectManager.Boton_ShowRegions.SetActive(true);
    }

    public void RegresarCosta()
    {
        gameObjectManager.SetActiveObjects(gameObjectManager.objetosCosta, false);
        ChangeSpriteGender();
        gameObjectManager.Identified_TargetName.text = "COSTA";
        gameObjectManager.Costa.SetActive(true);
        gameObjectManager.Marcadores_Costa.SetActive(true);
        gameObjectManager.Boton_ShowRegions.SetActive(true);
        gameObjectManager.Boton_ShowCosta.SetActive(false);
    }    
    public void RegresarSierra()
    {
        gameObjectManager.SetActiveObjects(gameObjectManager.objetosSierra, false);
        ChangeSpriteGender();
        gameObjectManager.Identified_TargetName.text = "SIERRA";
        gameObjectManager.Sierra.SetActive(true);
        gameObjectManager.Marcadores_Sierra.SetActive(true);
        gameObjectManager.Boton_ShowRegions.SetActive(true);
        gameObjectManager.Boton_ShowSierra.SetActive(false);
    }

    public void RegresarAmazonia()
    {
        gameObjectManager.SetActiveObjects(gameObjectManager.objetosAmazonia, false);
        ChangeSpriteGender();
        gameObjectManager.Identified_TargetName.text = "AMAZONÍA";
        gameObjectManager.Amazonia.SetActive(true);
        gameObjectManager.Marcadores_Amazonia.SetActive(true);
        gameObjectManager.Boton_ShowRegions.SetActive(true);
        gameObjectManager.Boton_ShowAmazonia.SetActive(false);
    }



}
