using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class ChangeSpriteRotacion : MonoBehaviour
{

    [SerializeField] private Sprite[] buttonSpritesGender;
    [SerializeField] private Image targetButtonGender;
    public bool isSpriteChanged = false;

    private static ChangeSpriteRotacion _instance;
    public static ChangeSpriteRotacion Instance
    {
        get
        {
            if (_instance == null)
            {
                // Busca la instancia existente en la escena
                _instance = FindFirstObjectByType<ChangeSpriteRotacion>();

                // Si no se encuentra, crea un nuevo GameObject y agrega el componente GameObjectManager
                if (_instance == null)
                {
                    GameObject managerObject = new GameObject("ChangeSpriteRotacion");
                    _instance = managerObject.AddComponent<ChangeSpriteRotacion>();
                }
            }
            return _instance;
        }
    }

    public void ChangeSpriteGender(){
        targetButtonGender.sprite = targetButtonGender.sprite == buttonSpritesGender[0] ? buttonSpritesGender[1] : buttonSpritesGender[0];
        isSpriteChanged = !isSpriteChanged; // Cambia el valor booleano
    }

}
