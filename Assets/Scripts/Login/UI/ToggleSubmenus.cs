using UnityEngine;

public class ToggleSubmenus : MonoBehaviour
{
    public GameObject submenus; // Referencia al GameObject que contiene los submenús

    private bool submenusVisible = false; // Bandera para rastrear si los submenús están visibles o no

    // Método para alternar la visibilidad de los submenús
    public void ToggleSubmenusVisibility()
    {
        // Si los submenús están visibles, los ocultamos; de lo contrario, los mostramos
        submenus.SetActive(!submenus.activeSelf);

        // Actualizamos la bandera de visibilidad
        submenusVisible = !submenusVisible;
    }
}

