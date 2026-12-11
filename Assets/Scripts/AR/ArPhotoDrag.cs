using UnityEngine;
using UnityEngine.EventSystems;

public class ArPhotoDrag : MonoBehaviour, IDragHandler
{
    public ArPhotoController controller;
    public void OnDrag(PointerEventData data) => controller.MoveCharacter(data.delta);
}
