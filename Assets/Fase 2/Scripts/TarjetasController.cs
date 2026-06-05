using System.Diagnostics;
using System.Runtime.Remoting.Messaging;
using UnityEngine;
using UnityEngine.UI;

public class TarjetasController : MonoBehaviour
{
    [SerializeField] private GameObject[] tarjetas; // Array de tarjetas a mostrar
    [SerializeField] private GameObject panelBotones; // Contenedor de los botones
    [SerializeField] private Button btnAtras; // Botón para ir atrás
    [SerializeField] private Button btnAdelante; // Botón para ir adelante
    [SerializeField] private Button btnComenzar; // Botón para finalizar las indicaciones

    private int tarjetaActual = 0; // Índice de la tarjeta actualmente visible

    [SerializeField] private NPCBloqueController npcBloqueController;
    //[SerializeField] private BloquesController bloquesController;

    [Header("Plano")]
    [SerializeField] private GameObject d1;
    [SerializeField] private Button d2;




    /// <summary>
    /// Configura las tarjetas para el bloque actual.
    /// </summary>
    /// <param name="nuevasTarjetas">Array de tarjetas a mostrar.</param>
    public void ConfigurarIndicaciones(GameObject[] nuevasTarjetas)
    {
        tarjetas = nuevasTarjetas; // Asigna las tarjetas para el bloque actual
        tarjetaActual = 0; // Reinicia el índice a la primera tarjeta
        UnityEngine.Debug.Log("tajetas Actual aqui: " + nuevasTarjetas);

        gameObject.SetActive(true);
        panelBotones.SetActive(true);

        ActualizarTarjetas(); // Muestra la tarjeta inicial
    }
    public void ActivarBotones()
    {
        panelBotones.SetActive(true); // Activa los botones de navegación
        ActualizarTarjetas(); // Actualiza la visibilidad de los botones
    }
    private void Start()
    {
        panelBotones.SetActive(false);
        d2.gameObject.SetActive(false);

        // Asignar los eventos de los botones
        btnAtras.onClick.AddListener(IrAtras);
        btnAdelante.onClick.AddListener(IrAdelante);
        btnComenzar.onClick.AddListener(FinalizarIndicaciones);
    }

    private void Update()
    {
        if (d1.gameObject.activeSelf)
        {
            UnityEngine.Debug.Log("El objeto está activo");
            d2.gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// Navega a la tarjeta anterior si no es la primera.
    /// </summary>
    private void IrAtras()
    {
        if (tarjetaActual > 0)
        {
            tarjetaActual--; // Disminuye el índice
            ActualizarTarjetas(); // Actualiza la tarjeta visible
        }
    }

    /// <summary>
    /// Navega a la tarjeta siguiente si no es la última.
    /// </summary>
    private void IrAdelante()
    {
        if (tarjetaActual < tarjetas.Length - 1)
        {
            tarjetaActual++; // Incrementa el índice
            ActualizarTarjetas(); // Actualiza la tarjeta visible
        }
    }
    public void ConfigurarNPC(NPCBloqueController npc)
    {
        npcBloqueController = npc;
        UnityEngine.Debug.Log($"NPC asignado dinámicamente al TarjetasController: {npc.gameObject.name}");
    }
    /// <summary>
    /// Finaliza las indicaciones y notifica al BloquesController.
    /// </summary>
    private void FinalizarIndicaciones()
    {
        UnityEngine.Debug.Log("Indicaciones completadas.");
        panelBotones.SetActive(false); // Oculta el panel de botones

        gameObject.SetActive(false); // Oculta el controlador de tarjetas

        if (npcBloqueController != null)
        {
            //bloquesController.ComenzarSimulacion(); // Notifica al BloquesController
            npcBloqueController.FinalizarIndicaciones(); // Notifica al BloquesController
        }
        else
        {
            UnityEngine.Debug.LogError("BloquesController no está asignado en TarjetasController.");
        }
    }


    /// <summary>
    /// Actualiza la tarjeta visible y los botones según la tarjeta actual.
    /// </summary>
    private void ActualizarTarjetas()
    {
        // Activa únicamente la tarjeta actual
        for (int i = 0; i < tarjetas.Length; i++)
        {
            tarjetas[i].SetActive(i == tarjetaActual);
        }

        // Configura la visibilidad de los botones
        btnAtras.gameObject.SetActive(tarjetaActual > 0); // Oculta "Atrás" si está en la primera tarjeta
        btnAdelante.gameObject.SetActive(tarjetaActual < tarjetas.Length - 1); // Oculta "Adelante" si está en la última tarjeta
        btnComenzar.gameObject.SetActive(tarjetaActual == tarjetas.Length - 1); // Activa "Comenzar" solo en la última tarjeta
    }
}
