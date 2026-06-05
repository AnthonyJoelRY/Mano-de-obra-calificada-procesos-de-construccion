using UnityEngine;

public class RetroCameraController : MonoBehaviour
{
    [SerializeField] private float sensibilidad = 2f; // Sensibilidad del mouse
    [SerializeField] private float limiteVertical = 30f; // Límite del movimiento vertical

    private float rotacionVertical = 0f; // Ángulo actual de rotación vertical

    void Update()
    {
        // Lee la entrada del mouse
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidad;

        // Ajusta la rotación vertical
        rotacionVertical -= mouseY;
        rotacionVertical = Mathf.Clamp(rotacionVertical, -limiteVertical, limiteVertical); // Limita el rango

        // Aplica la rotación vertical
        transform.localRotation = Quaternion.Euler(rotacionVertical, -90.0f, 0f);
    }
}
