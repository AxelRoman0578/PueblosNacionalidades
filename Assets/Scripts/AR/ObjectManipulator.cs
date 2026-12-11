using UnityEngine;
using Vuforia;

public class ObjectManipulator : MonoBehaviour
{
    private Touch touch;
    private Touch touchZero;
    private Touch touchOne;
    private Vector2 touchZeroPrevPos;
    private Vector2 touchOnePrevPos;
    private float prevTouchDeltaMag;
    private float touchDeltaMag;
    private float deltaMagnitudeDiff;
    private Vector3 initialScale;
    private Vector3 originalScale;

    void Start()
    {
        // Guardar la escala original del objeto
        originalScale = transform.localScale;
        
        // Establecer la escala inicial del objeto a la escala original
        initialScale = originalScale;
    }

    void Update()
    {
        // Verificar si hay un solo toque
        if (Input.touchCount == 1)
        {
            touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Moved)
            {
                float rotationSpeed = 0.2f;
                float rotationY = touch.deltaPosition.x * rotationSpeed;
                transform.Rotate(0, -rotationY, 0);
            }
        }
        // Verificar si hay dos toques
        else if (Input.touchCount == 2)
        {
            touchZero = Input.GetTouch(0);
            touchOne = Input.GetTouch(1);

            touchZeroPrevPos = touchZero.position - touchZero.deltaPosition;
            touchOnePrevPos = touchOne.position - touchOne.deltaPosition;

            prevTouchDeltaMag = (touchZeroPrevPos - touchOnePrevPos).magnitude;
            touchDeltaMag = (touchZero.position - touchOne.position).magnitude;

            deltaMagnitudeDiff = prevTouchDeltaMag - touchDeltaMag;

            float scaleSpeed = 0.01f;
            transform.localScale += Vector3.one * (-deltaMagnitudeDiff * scaleSpeed);

            // Definir los límites de escala mínima y máxima en función de la escala inicial
            float minScaleFactor = 0.75f;
            float maxScaleFactor = 2.5f;
            Vector3 minScale = originalScale * minScaleFactor;
            Vector3 maxScale = originalScale * maxScaleFactor;
            transform.localScale = new Vector3(
                Mathf.Clamp(transform.localScale.x, minScale.x, maxScale.x),
                Mathf.Clamp(transform.localScale.y, minScale.y, maxScale.y),
                Mathf.Clamp(transform.localScale.z, minScale.z, maxScale.z)
            );
        }
    }

    // Método para cambiar el image target y restablecer la escala
    public void ChangeImageTarget()
    {
        transform.localScale = originalScale;
    }
}
