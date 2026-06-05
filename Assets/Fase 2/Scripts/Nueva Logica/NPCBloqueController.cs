using UnityEngine;
using TMPro;
using System.Linq;
using UnityEngine.UI;
using UnityStandardAssets.Characters.FirstPerson;
using System.Diagnostics;
using System.Collections;


public class NPCBloqueController : MonoBehaviour
{
    [Header("Configuración del Bloque")]
    [SerializeField] private bool esBloqueInicial = false;
   
    public bool esPracticaEvaluativa = false; // Nueva variable para trackear el modo


    [Header("Paneles")]
    [SerializeField] private GameObject panelSimulacion; // Panel de simulación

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
    [SerializeField] private GameObject botonTest;
    [SerializeField] private GameObject notificacionUI;
    [SerializeField] private GameObject panelE;
    [SerializeField] private GameObject panelAvisoA;

    public GameObject panelProgresoPendiente;

    [Header("Cámaras")]
    [SerializeField] private Camera camaraJugador;
    [SerializeField] private Camera camaraTest;

    private FirstPersonController fpsController;
    private bool puedeHablarConNPC = false; // Controla si el jugador puede interactuar con el NPC
    private bool enIndicaciones = false; // Controla si está mostrando indicaciones

    [Header("Simulación")]
    [SerializeField] private MonoBehaviour scriptSimulacion; // Script específico para la simulación del bloque
    [SerializeField] private Bloque1Flow scriptSimulacion6; // Script específico para la simulación del bloque
    [SerializeField] private Bloque2Flow scriptSimulacion7; // Script específico para la simulación del bloque

    [SerializeField] private BloquesController1 bloquesController; // Script específico para la simulación del bloque
    [SerializeField] private MisionManager misionManager;
    [SerializeField] private int numeroBloque;

    [Header("Scripts")]
    [SerializeField] private GaleriaPlanos bloquePlanos; // Script específico para la simulación del bloque
    [SerializeField] private GameObject botonPlanos; // Script específico para la simulación del bloque


    [Header("UI-2")]
    [SerializeField] private GameObject panelJEFE; //panel aviso de hablar con el NPC

    //
    [SerializeField] private GameObject imagenMision; // Script específico para la simulación del bloque
    //
   
    private bool puedeInteractuar = false;

    private FireBaseControllerMisiones fireBaseControllerMisiones;


    //Sistema de Guardado
    public bool excavacion;
    public int contClick = 0;
    //

    void Awake()
    {
        //_inventario = GameObject.Find("inventario").GetComponent<inventario>();
        //interaccionNPC = GameObject.Find("Constructor IdleBreathing").GetComponent<interaccionNPC>();
        fireBaseControllerMisiones = GameObject.Find("ControllerMisionesFirebase").GetComponent<FireBaseControllerMisiones>();
    }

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
        if (misionManager != null)
        {
            misionManager.CambiarBloque(numeroBloque);

            UnityEngine.Debug.Log($"Misiones del bloque {numeroBloque} cargadas.");
        }
        else
        {
            UnityEngine.Debug.LogError("MisionManager no asignado en el NPC.");
        }
        panelIndicaciones.SetActive(false);
        panelTest.SetActive(false);
        botonTest.gameObject.SetActive(false);

        btnPracticaGuiada.onClick.AddListener(IniciarPracticaGuiada);
        btnPracticaEvaluativa.onClick.AddListener(IniciarPracticaEvaluativa);

        panelBotones.SetActive(false);
        d2.gameObject.SetActive(false);

       

    }

    public static bool miVariableGlobal = false;
    public static bool miVariableGlobal2 = false;

    void Update()
    {
        if (puedeInteractuar && Input.GetKeyDown(KeyCode.E))
        {
            IniciarIndicaciones();
            panelJEFE.SetActive(false);
        }
        //Sistema de Guardado
        if (excavacion && contClick == 3)
        {
            panelIndicaciones.SetActive(false);
            botonTest.gameObject.SetActive(true); // Activa el test del bloque
            UnityEngine.Debug.LogWarning("Ingresa a exacvacion y contClick 3");
            //bloque2Flow.Start();
            UnityEngine.Debug.LogWarning("inicia el star");
            /*panelPrimeraMision.SetActive(false);
            imgPrimeraMision.SetActive(false);
            imgRecuerda.SetActive(false);
            panelAgradecimiento.SetActive(true);
            imagenMisionSuperior.SetActive(false);
            panelCorreo.SetActive(false);
            inventario.btnSiguiente.interactable = true;*/
        }
        //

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
            panelE.SetActive(true);
            mensajeUI.text = "'E' para interactuar";
        }
    }

    private void OnTriggerExit(Collider other)
    {
        puedeInteractuar = false;
        mensajeUI.text = "";
        panelE.SetActive(false);

    }

    private void PanelControlProgresoGuiada()
    {
        
        //panelPracticaIndicaciones.SetActive(false);
        if (fireBaseControllerMisiones.cargoProgresoF2)
        {
            panelProgresoPendiente.SetActive(true);
        }
        else
        {
            pararJuego(false, 1);
            UnityEngine.Debug.Log("asd");
            mensajeUI.text = "Habla con el NPC para continuar";
            puedeHablarConNPC = true;
        }

    }

    

    private void PanelControlProgresoEvaluativa()
    {
        //panelInfdicaciones.SetActive(false);
        //panelIndicaciones2.SetActive(false);
        //panelFasesIndicaciones.SetActive(false);
        //panelPracticaIndicaciones.SetActive(false);
        if (fireBaseControllerMisiones.cargoProgresoF2)
        {
            panelProgresoPendiente.SetActive(true);
        }
        else
        {
            puedeHablarConNPC = true;
        }

    }


    private void IniciarPracticaGuiada()
    {
        // Desbloquear movimiento y mostrar mensaje
        panelGeneral.SetActive(false);
        PanelControlProgresoGuiada();
        //pararJuego(false, 1);
        //UnityEngine.Debug.Log("asd");
        //mensajeUI.text = "Habla con el NPC para continuar";

        //puedeHablarConNPC = true;



    }

    private void IniciarPracticaEvaluativa()
    {
        miVariableGlobal2 = true;
        esPracticaEvaluativa = true; // Marcamos que estamos en práctica evaluativa
        // Saltar las indicaciones y comenzar la simulación
        panelGeneral.SetActive(false);
        pararJuego(false, 1);
        if (notificacionUI != null)
        {
            notificacionUI.SetActive(false);
        }
        mensajeUI.text = "Habla con el NPC para continuar";
        puedeHablarConNPC = true;
        //Invoke(nameof(IniciarSimulacion), 2f); // Retraso para dar tiempo al mensaje
    }

    private void IniciarIndicaciones()
    {
        tarjetasController.ConfigurarNPC(this);

        pararJuego(true, 0);
        mensajeUI.text = "";
        panelIndicaciones.SetActive(true);
        panelE.SetActive(false);

        ConfigurarTarjetas();

        tarjetasController.ActivarBotones(); // Activa las tarjetas para las indicaciones
    }
    
    public void FinalizarIndicaciones()
    {
        //pararJuego(false, 1);
        //panelIndicaciones.SetActive(false);
        //Invoke(nameof(npcbye),0.2f);
        //IniciarSimulacion();
        if (esBloqueInicial)
        {
            if (esPracticaEvaluativa)
            {
                panelIndicaciones.SetActive(false);
                ActivarPlano();
                panelAvisoA.SetActive(false);
                IniciarSimulacion();
                Invoke(nameof(npcbye), 0.2f);
                pararJuego(false, 1);
            }
            else
            {
                panelIndicaciones.SetActive(false);
                panelAvisoA.SetActive(true);
                ActivarPlano();
            }
            
        }
        else
        {
            pararJuego(false, 1);
            panelIndicaciones.SetActive(false);
            IniciarSimulacion();
            Invoke(nameof(npcbye), 0.2f);
        }

    }

    public void ContinuarSimulacion()
    {
        pararJuego(false, 1);
        panelAvisoA.SetActive(false);  // Ocultar la interfaz
        miVariableGlobal = false;
        IniciarSimulacion();  // Continuar con la simulación
        Invoke(nameof(npcbye), 0.2f);
    }
    
    public void ActivarPlano()
    {
        //activa un script y deja visible el boton 
        bloquePlanos.enabled = true;
        botonPlanos.SetActive(true);
        miVariableGlobal =true;
    }
    public void npcbye() 
    {
      this.enabled = false; 
    }

    public void IniciarSimulacion()
    {
        scriptSimulacion.enabled = true;
        panelSimulacion.SetActive(true);
        botonPlanos.SetActive(true);
        imagenMision.SetActive(true);
        mensajeUI.text = "";
        //
        
        //
        if (esPracticaEvaluativa)
        {
            mensajeUI.text = ""; // No mostrar mensaje en práctica evaluativa
            Invoke(nameof(simdes), 2f); // Retraso para dar tiempo al mensaje
            UnityEngine.Debug.Log("aqui no pasa nada");

        }
        UnityEngine.Debug.Log("aqui no hay anda 1" + scriptSimulacion);
        
        
        
    }
    public void simdes()
    {
        notificacionUI.SetActive(false);

    }
    public void FinalizarSimulacion()
    {
        
        scriptSimulacion.enabled = false;
        //scriptSimulacion = null;
        panelSimulacion.SetActive(false);
        botonPlanos.SetActive(false);
        imagenMision.SetActive(false);
        //mensajeUI.text = "Simulación completada. Realiza el test";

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
        mensajeUI.text = "";
        //mensajeUI.text = "Habla con el NPC para recibir las indicaciones.";
        panelJEFE.SetActive(true);
        botonTest.SetActive(false);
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