using System.Collections;
using System.Collections.Generic;
using UnityStandardAssets.Characters.FirstPerson;
using UnityEngine;
using TMPro;

using UnityEngine.UI;
using System.Diagnostics;

public class Fase4Manager : MonoBehaviour
{
    [SerializeField] private GameObject personaje; // Referencia al personaje
    [SerializeField] private GameObject npc; // NPC para interacción
    [SerializeField] private GameObject panelIndicaciones; // Panel con las pantallas de indicaciones
    [SerializeField] private TextMeshProUGUI mensajeUI; // Texto para mostrar mensajes al jugador
    [SerializeField] private Button btnPracticaGuiada;
    [SerializeField] private Button btnPracticaEvaluativa;
    [SerializeField] private GameObject panelGeneral;
    [SerializeField] private Collider colliderDeteccion;
    [SerializeField] private TarjetasController tarjetasController;

    [SerializeField] private GameObject panelBotones; // Contenedor de los botones
    [SerializeField] private Button d2;


    private FirstPersonController fpsController;
    private bool puedeHablarConNPC = false; // Controla si el jugador puede interactuar con el NPC
    private bool enIndicaciones = false; // Controla si está mostrando indicaciones

    private int bloqueActual = 0; // Bloque actual


    void Start()
    {
        fpsController = personaje.GetComponent<FirstPersonController>();
        pararJuego(true, 0);


        //Configurar botones
        btnPracticaGuiada.onClick.AddListener(IniciarPracticaGuiada);
        btnPracticaEvaluativa.onClick.AddListener(IniciarPracticaEvaluativa);

        //Asegurar que el panel de indicaciones esté inactivo al inicio
        panelIndicaciones.SetActive(false);
        panelBotones.SetActive(false);
        d2.gameObject.SetActive(false);
    }

    void Update()
    {
        // Detectar interacción con el NPC
        if (puedeHablarConNPC && Input.GetKeyDown(KeyCode.T) && !enIndicaciones)
        {
            MostrarIndicaciones();

            tarjetasController.ActivarBotones(); // Activa los botones de las tarjetas

        }
    }


    public void ConfigurarBloque(int nuevoBloque)
    {
        bloqueActual = nuevoBloque;
        mensajeUI.text = $"Dirígete al NPC para recibir las indicaciones del bloque {bloqueActual + 1}.";
        npc.SetActive(true);
        // Reiniciar estados
        puedeHablarConNPC = true;
        enIndicaciones = false;
        panelIndicaciones.SetActive(false);
    }

    //private void BloquearMovimiento()
    //{
    //    if (fpsController != null)
    //    {
    //        fpsController.enabled = false;
    //    }
    //    Cursor.lockState = CursorLockMode.None;
    //    Cursor.visible = true;
    //}

    //private void DesbloquearMovimiento()
    //{
    //    if (fpsController != null)
    //    {
    //        fpsController.enabled = true;
    //    }
    //    Cursor.lockState = CursorLockMode.Locked;
    //    Cursor.visible = false;
    //}

    public void pararJuego(bool estado, int time)
    {
        //Obtén el script del jugador
       FirstPersonController fpsScript = GameObject.FindGameObjectWithTag("Player").GetComponent<FirstPersonController>();

        //Cambia el estado del tiempo y habilitación del script
        Time.timeScale = time;
        fpsScript.enabled = !estado;

        //Muestra u oculta el cursor
        Cursor.visible = estado;
        Cursor.lockState = estado ? CursorLockMode.None : CursorLockMode.Locked;
    }


    private void IniciarPracticaGuiada()
    {
        //Desbloquear movimiento y mostrar mensaje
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
        Invoke(nameof(ComenzarSimulacion), 2f); // Retraso para dar tiempo al mensaje
    }

    private void MostrarIndicaciones()
    {
        // Bloquear movimiento y mostrar panel de indicaciones
        pararJuego(true, 0);
        mensajeUI.text = ""; // Limpiar mensaje
        panelIndicaciones.SetActive(true);
        enIndicaciones = true;
    }

    public void FinalizarIndicaciones()
    {
        // Ocultar panel de indicaciones y comenzar la simulación
        panelIndicaciones.SetActive(false);
        pararJuego(false, 1);
        enIndicaciones = false;
        ComenzarSimulacion();
    }

    //public void ComenzarSimulacion()
    //{
    //    pararJuego(false, 1);
    //}

    public void ComenzarSimulacion()
    {
        enIndicaciones = false;
        mensajeUI.text = "Simulación en progreso...";
        UnityEngine.Debug.Log("¡Simulación iniciada!");
        pararJuego(false, 1);

        // Aquí puedes agregar la lógica específica de la simulación
    }

    private void OnTriggerEnter(Collider other)
    {
        // Detectar si el jugador se acerca al NPC
        if (other.tag == "Player")
        {
            puedeHablarConNPC = true;
            mensajeUI.text = "Presiona 'E' para hablar con el NPC.";

        }

    }

    private void OnTriggerExit(Collider other)
    {
        // Detectar si el jugador se aleja del NPC
        if (other.tag == "Player")
        {
            puedeHablarConNPC = false;
            mensajeUI.text = "";
        }
    }
}
