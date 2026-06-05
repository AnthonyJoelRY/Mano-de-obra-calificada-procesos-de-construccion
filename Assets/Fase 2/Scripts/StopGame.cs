using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;


public class StopGame : MonoBehaviour
{
    private FirstPersonController fpsController;

    public void pararJuego(bool estado, int time)
    {
        // Obtén el script del jugador
        FirstPersonController fpsScript = GameObject.FindGameObjectWithTag("Player").GetComponent<FirstPersonController>();

        // Cambia el estado del tiempo y habilitación del script
        Time.timeScale = time;
        fpsScript.enabled = !estado;

        // Muestra u oculta el cursor
        Cursor.visible = estado;
        Cursor.lockState = estado ? CursorLockMode.None : CursorLockMode.Locked;
    }
}
