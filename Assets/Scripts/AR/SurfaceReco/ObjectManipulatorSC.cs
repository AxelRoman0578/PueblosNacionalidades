using System.Linq;
using UnityEngine;
using Vuforia;

public class ObjectManipulatorSC : MonoBehaviour
{
    private Vector2 initialTouchPosition;
    private float rotationSpeed = 5.0f;

    private float touchDis; // Para almacenar la distancia entre los dedos

    private ChangeSpriteRotacion changeSpriteRotacion;

    private void Update()
    {
        changeSpriteRotacion = ChangeSpriteRotacion.Instance;
        if (Input.touchCount == 1 && changeSpriteRotacion.isSpriteChanged == true)
        {
            Touch touch = Input.GetTouch(0);

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    initialTouchPosition = touch.position;
                    break;
                case TouchPhase.Moved:
                    RotateARObject(touch);
                    break;
            }
        }
        else if (Input.touchCount == 2 && changeSpriteRotacion.isSpriteChanged == true)
        {
            Touch touchOne = Input.GetTouch(0);
            Touch touchTwo = Input.GetTouch(1);

            switch (touchOne.phase)
            {
                case TouchPhase.Began:
                    touchDis = Vector2.Distance(touchTwo.position, touchOne.position);
                    break;
                case TouchPhase.Moved:
                    ScaleARObject(touchOne, touchTwo);
                    break;
            }
        }
        
    }

    private void RotateARObject(Touch touch)
    {
        // Calcula la diferencia de posición entre el toque actual y la posición inicial
        Vector2 touchDelta = touch.position - initialTouchPosition;

        // Calcula el ángulo de rotación basado en la diferencia de posición en el eje X
        float rotationAngleY = touchDelta.y * rotationSpeed* Time.deltaTime;

        // Aplica la rotación al objeto AR alrededor del eje Y (up)
        transform.Rotate(Vector3.up, rotationAngleY, Space.World);

        // Actualiza la posición inicial para el próximo frame
        initialTouchPosition = touch.position;
    }

    private void ScaleARObject(Touch touchOne, Touch touchTwo)
    {
        Vector2 currentTouchPosDiff = touchTwo.position - touchOne.position;
        float currentTouchDis = Vector2.Distance(touchTwo.position, touchOne.position);

        float diffDis = currentTouchDis - touchDis;

        // Ajusta la escala proporcionalmente a la distancia entre los dedos
        float scaleFactor = Mathf.Sign(diffDis) * currentTouchDis * 0.001f;

        // Limita la escala dentro de ciertos valores mínimos y máximos
        float minScale = 0.5f;
        float maxScale = 2.0f;
        Vector3 newScale = transform.localScale + Vector3.one * scaleFactor;
        newScale = Vector3.ClampMagnitude(newScale, maxScale);
        newScale = Vector3.Max(newScale, Vector3.one * minScale);

        // Aplica la escala suavemente
        transform.localScale = Vector3.Lerp(transform.localScale, newScale, Time.deltaTime * 5f);

        touchDis = currentTouchDis;
    }
}
