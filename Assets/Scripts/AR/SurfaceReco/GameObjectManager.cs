using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameObjectManager : MonoBehaviour
{
    // Variables estáticas para la instancia Singleton
    private static GameObjectManager _instance;
    public static GameObjectManager Instance
    {
        get
        {
            if (_instance == null)
            {
                // Busca la instancia existente en la escena
                _instance = FindFirstObjectByType<GameObjectManager>();

                // Si no se encuentra, crea un nuevo GameObject y agrega el componente GameObjectManager
                if (_instance == null)
                {
                    GameObject managerObject = new GameObject("GameObjectManager");
                    _instance = managerObject.AddComponent<GameObjectManager>();
                }
            }
            return _instance;
        }
    }

    // Regiones
    [Header("Regiones")]
    public GameObject Sierra;
    public GameObject Costa;
    public GameObject Amazonia;

    // Marcadores
    [Header("Marcadores")]
    public GameObject Marcadores_Costa;
    public GameObject Marcadores_Sierra;
    public GameObject Marcadores_Amazonia;

    // Arrays de GameObjects
    public GameObject[] objetosCosta;
    public GameObject[] objetosSierra;
    public GameObject[] objetosAmazonia;

    // Botones de mostrar regiones
    [Header("Botones Regiones")]
    public GameObject Boton_ShowRegions;
    public GameObject Boton_ShowCosta;
    public GameObject Boton_ShowSierra;
    public GameObject Boton_ShowAmazonia;

    public Text Identified_TargetName;

    // Método Awake para inicialización
    private void Awake()
    {
        // Asegura que solo haya una instancia del GameObjectManager en la escena
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            _instance = this;
            // These references belong to this scene and must be recreated on re-entry.
        }
    }
    public void SetActiveObjects(GameObject[] objects, bool value)
    {
        foreach (var obj in objects)
        {
            obj.SetActive(value);
        }
    }

}
