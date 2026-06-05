using UnityEngine;
using TMPro;
using static System.Net.Mime.MediaTypeNames;

public class NPC4Interaction : MonoBehaviour
{
    [Header("Configuración UI")]
    [SerializeField] private GameObject panelMensajeFinal; // Panel de UI con el mensaje
    [SerializeField] private TextMeshProUGUI textoMensaje; // Texto de felicitaciones
    [SerializeField] private string mensaje = "¡Felicidades! Has completado la simulación.";
    [SerializeField] private StopGame stpgm; // Scripts de los NPCs para cada bloque


    [Header("Interacción")]
    [SerializeField] private KeyCode teclaInteraccion = KeyCode.E;
    [SerializeField] private GameObject panelE; // UI que muestra "Presiona E"
    [SerializeField] private TextMeshProUGUI mensajeE; // UI que muestra "Presiona E"

    [Header("UI-2")]
    [SerializeField] private GameObject panelJEFE; //panel aviso de hablar con el NPC

    private bool jugadorEnRango = false;

    void Update()
    {
        if (jugadorEnRango && Input.GetKeyDown(teclaInteraccion))
        {
            MostrarMensajeFinal();
            panelJEFE.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorEnRango = true;
            panelE.SetActive(true); // Muestra "Presiona E"
            mensajeE.text = "Presione E para interactuar";
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorEnRango = false;
            panelE.SetActive(false); // Oculta "Presiona E"
            mensajeE.text = "";
        }
    }

    private void MostrarMensajeFinal()
    {
        stpgm.pararJuego(true, 0);

        // Configurar el mensaje
        if (textoMensaje != null)
        {
            textoMensaje.text = mensaje;
        }

        // Mostrar el panel
        panelMensajeFinal.SetActive(true);

        // Deshabilitar la interacción
        panelE.SetActive(false);

    }

    // Llamado desde el botón "Aceptar" en el panelMensajeFinal
    public void ReanudarJuego()
    {
        // Reanudar el juego
        Time.timeScale = 1;

        // Ocultar el panel
        panelMensajeFinal.SetActive(false);

        // Restaurar el cursor
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}