using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;
public class Fase4Inicio : MonoBehaviour
{
    [SerializeField] private GameObject personaje; // Referencia al objeto del personaje
    private FirstPersonController fpsController;

    void Start()
    {
        // Obtener el script de control del personaje
        fpsController = personaje.GetComponent<FirstPersonController>();
        if (fpsController != null)
        {
            fpsController.enabled = false; // Desactivar el control del personaje
        }
        Cursor.lockState = CursorLockMode.None; // Mostrar y desbloquear el cursor
        Cursor.visible = true; // Hacer visible el cursor
    }

    public void ActivarMovimientoPersonaje()
    {
        // Reactivar el control del personaje cuando se necesite
        if (fpsController != null)
        {
            fpsController.enabled = true;
        }
        Cursor.lockState = CursorLockMode.Locked; // Bloquear el cursor al centro de la pantalla
        Cursor.visible = false; // Ocultar el cursor
    }
}
