using System.Diagnostics;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static System.Net.Mime.MediaTypeNames;

public class BloquesController : MonoBehaviour
{
    [Header("Controladores")]
    [SerializeField] private TarjetasController tarjetasController; // Referencia al script de tarjetas
    [SerializeField] private Fase4Manager fase4manager;


    [Header("Paneles")]
    [SerializeField] private GameObject panelSimulacion; // Panel de simulación
    [SerializeField] private GameObject panelTest; // Panel de test

    [Header("Bloques")]
    [SerializeField] private GameObject[] tarjetasPorBloque; // GameObjects de las tarjetas para cada bloque
    [SerializeField] private string[] bloquesNombres; // Nombres descriptivos de los bloques
    [SerializeField] private MonoBehaviour[] simulacionesPorBloque; // Scripts de simulación para cada bloque

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI mensajeUI; // Texto para mostrar mensajes al jugador

    [Header("Cámaras")]
    [SerializeField] private Camera camaraJugador;
    [SerializeField] private Camera camaraTest;
    private int bloqueActual = 0;



    void Start()
    {
        IniciarBloque();
    }

    private void IniciarBloque()
    {
        // Mostrar el nombre del bloque actual en la UI
        mensajeUI.text = $"Parte {bloqueActual + 1}: {bloquesNombres[bloqueActual]}";
        UnityEngine.Debug.Log("Bloque Actual aqui: " + bloqueActual);

        // Activar y configurar las tarjetas para el bloque actual
        ConfigurarTarjetasDelBloque();
    }

    private void ConfigurarTarjetasDelBloque()
    {
        Transform padreTarjetas = tarjetasPorBloque[bloqueActual].transform; // Referencia al GameObject padre
        GameObject[] tarjetas = padreTarjetas.Cast<Transform>() // Solo hijos directos
            .Select(hijo => hijo.gameObject) // Convierte a GameObject
            .ToArray();

        // Configurar las tarjetas en el TarjetasController
        tarjetasController.ConfigurarIndicaciones(tarjetas);
    }


    public void ComenzarSimulacion()
    {
        // Ocultar las tarjetas y mostrar el panel de simulación
        tarjetasController.gameObject.SetActive(false);
        //panelSimulacion.SetActive(true);
        fase4manager.ComenzarSimulacion(); // Notifica al BloquesController

        // Activar el script de simulación correspondiente al bloque actual
        for (int i = 0; i < simulacionesPorBloque.Length; i++)
        {
            simulacionesPorBloque[i].enabled = (i == bloqueActual); // Activa solo el bloque actual
        }

        //mensajeUI.text = $"Realiza la simulación del bloque {bloqueActual + 1}.";
    }
    public void ActivarBloqueActual()
    {
        if (simulacionesPorBloque[bloqueActual] != null)
        {
            simulacionesPorBloque[bloqueActual].enabled = true; // Activa el script del bloque actual
        }
    }


    public void FinalizarSimulacion()
    {
        // Desactivar la simulación actual
        simulacionesPorBloque[bloqueActual].enabled = false;

        // Ocultar la simulación y mostrar el test
        //panelSimulacion.SetActive(false);
        panelTest.SetActive(true);
        if (camaraJugador != null) camaraJugador.gameObject.SetActive(false);
        if (camaraTest != null) camaraTest.gameObject.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;  // Pausar

        mensajeUI.text = $"Completa el test del bloque {bloqueActual + 1}.";
    }


    public void CompletarTest()
    {
        panelTest.SetActive(false);
        mensajeUI.text = $"Test del bloque {bloqueActual + 1} completado.";
        UnityEngine.Debug.Log("Bloque Actual aqui: " + bloqueActual);

        bloqueActual++;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = false;
        Time.timeScale = 1f;
        if (camaraJugador != null) camaraJugador.gameObject.SetActive(true);
        if (camaraTest != null) camaraTest.gameObject.SetActive(false);
        UnityEngine.Debug.Log("Bloque" + bloqueActual);
        if (bloqueActual < bloquesNombres.Length)
        {
            //fase4manager.ConfigurarBloque(bloqueActual);
            Invoke(nameof(IniciarBloque), 3f);
        }
        else
        {
            FinalizarFase();
        }
    }

    private void FinalizarFase()
    {
        mensajeUI.text = "¡Fase completada! Felicidades.";
        UnityEngine.Debug.Log("¡Fase completada!");
        // Aquí puedes agregar lógica para guardar progreso o regresar al menú principal
    }
}
