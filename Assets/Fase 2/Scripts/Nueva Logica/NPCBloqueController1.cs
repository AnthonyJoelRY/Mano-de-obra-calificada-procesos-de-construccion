using UnityEngine;
using TMPro;
using System.Linq;
using UnityEngine.UI;
using UnityStandardAssets.Characters.FirstPerson;
using System.Diagnostics;


public class NPCBloqueController1 : MonoBehaviour
{
    [Header("Configuración del Bloque")]
    [SerializeField] private bool esBloqueInicial = false;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI mensajeUI;
    [SerializeField] private GameObject panelIndicaciones;
    [SerializeField] private TarjetasController tarjetasController;
    [SerializeField] private GameObject panelTest;
    [SerializeField] private GameObject panelBotones;
    [SerializeField] private GameObject panelGeneral;
    [SerializeField] private Button d2;
    [SerializeField] private Button btnPracticaGuiada;
    [SerializeField] private Button btnPracticaEvaluativa;
    [SerializeField] private GameObject personaje; // Referencia al personaje
    [SerializeField] private Button botonTest;

    [Header("Cámaras")]
    [SerializeField] private Camera camaraJugador;
    [SerializeField] private Camera camaraTest;

    private FirstPersonController fpsController;
    private bool puedeHablarConNPC = false; // Controla si el jugador puede interactuar con el NPC
    private bool enIndicaciones = false; // Controla si está mostrando indicaciones

    [Header("Simulación")]
    [SerializeField] private MonoBehaviour scriptSimulacion; // Script específico para la simulación del bloque
    [SerializeField] private BloquesController1 bloquesController; // Script específico para la simulación del bloque

    private bool puedeInteractuar = false;

    void Start()
    {

        fpsController = personaje.GetComponent<FirstPersonController>();
        if (esBloqueInicial)
        {
            pararJuego(true, 0);
        }
        else
        {
            pararJuego(false, 1);
        }
        //pararJuego(true, 0);//Problema para el resto de bloques

        panelIndicaciones.SetActive(false);
        panelTest.SetActive(false);
        botonTest.gameObject.SetActive(false);

        btnPracticaGuiada.onClick.AddListener(IniciarPracticaGuiada);
        btnPracticaEvaluativa.onClick.AddListener(IniciarPracticaEvaluativa);

        panelBotones.SetActive(false);
        d2.gameObject.SetActive(false);


    }

    void Update()
    {
        if (puedeInteractuar && Input.GetKeyDown(KeyCode.E))
        {
            IniciarIndicaciones();
        }
    }

    private void ConfigurarTarjetas()
    {
        Transform padreTarjetas = panelIndicaciones.transform; // Referencia al padre de las tarjetas
        GameObject[] tarjetas = padreTarjetas.Cast<Transform>() // Solo hijos directos
            .Select(hijo => hijo.gameObject) // Convierte a GameObject
            .ToArray();

        if (tarjetas.Length == 0)
        {
            UnityEngine.Debug.LogError($"No se encontraron tarjetas configuradas para el NPC {gameObject.name}");
            return;
        }

        // Configurar las tarjetas en el TarjetasController
        tarjetasController.ConfigurarIndicaciones(tarjetas);
        UnityEngine.Debug.Log($"Se configuraron {tarjetas.Length} tarjetas para el NPC {gameObject.name}");
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            puedeInteractuar = true;
            mensajeUI.text = "Presiona 'E' para hablar con el NPC.";
        }
    }

    private void OnTriggerExit(Collider other)
    {
        puedeInteractuar = false;
        mensajeUI.text = "";
    }

    private void IniciarPracticaGuiada()
    {
        // Desbloquear movimiento y mostrar mensaje
        panelGeneral.SetActive(false);
        pararJuego(false, 1);
        UnityEngine.Debug.Log("asd");
        mensajeUI.text = "Habla con el NPC para recibir las indicaciones.";
        puedeHablarConNPC = true;



    }

    private void IniciarPracticaEvaluativa()
    {
        // Saltar las indicaciones y comenzar la simulación
        pararJuego(false, 1);
        mensajeUI.text = "Iniciando simulación...";
        Invoke(nameof(IniciarSimulacion), 2f); // Retraso para dar tiempo al mensaje
    }

    private void IniciarIndicaciones()
    {
        pararJuego(true, 0);
        mensajeUI.text = "";
        panelIndicaciones.SetActive(true);

        ConfigurarTarjetas();

        tarjetasController.ActivarBotones(); // Activa las tarjetas para las indicaciones
    }

    public void FinalizarIndicaciones()
    {
        pararJuego(false, 1);
        panelIndicaciones.SetActive(false);
        IniciarSimulacion();
    }

    public void IniciarSimulacion()
    {
        scriptSimulacion.enabled = true;
        mensajeUI.text = "Simulación en progreso...";
        UnityEngine.Debug.Log("aqui no hay anda 1" + scriptSimulacion);
    }

    public void FinalizarSimulacion()
    {
        scriptSimulacion.enabled = false;
        mensajeUI.text = "Simulación completada. Realiza el test.";

        //panelTest.SetActive(true); // Activa el test del bloque
        botonTest.gameObject.SetActive(true); // Activa el test del bloque
        if (camaraJugador != null) camaraJugador.gameObject.SetActive(false);
        if (camaraTest != null) camaraTest.gameObject.SetActive(true);
        pararJuego(true, 0);
    }

    public void CompletarTest()
    {
        panelTest.SetActive(false);
        mensajeUI.text = "Bloque completado. ¡Bien hecho!";
        // Aquí puedes notificar al BloquesController para continuar con el siguiente bloque
        if (camaraJugador != null) camaraJugador.gameObject.SetActive(true);
        if (camaraTest != null) camaraTest.gameObject.SetActive(false);
        pararJuego(false, 1);
        bloquesController.AvanzarAlSiguienteBloque();

    }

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