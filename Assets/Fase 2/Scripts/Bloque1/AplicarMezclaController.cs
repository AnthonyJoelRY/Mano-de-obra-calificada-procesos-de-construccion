using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using TMPro;

public class AplicarMezclaController : MonoBehaviour
{
    [SerializeField] private GameObject mezclaLista; // Objeto de la mezcla lista
    [SerializeField] private GameObject[] zonasAplicacion; // Zonas donde se aplica la mezcla
    [SerializeField] private TMPro.TextMeshProUGUI mensajeUI; // Mensaje de UI para instrucciones


    [SerializeField] private GameObject[] objetosASeguir;

    private bool mezclaRecogida = false; // Indica si la mezcla ha sido recogida
    private int zonasCompletadas = 0; // Contador de zonas completadas

    [SerializeField] private Bloque1Flow bloque1Flow; // Referencia al flujo del bloque
    [SerializeField] private GameObject npcMezcla; // NPC para la dosificación
    [SerializeField] private GameObject carretillaJugador; // Pico player

    [SerializeField] private MisionManager misionManager; // Referencia al MisionManager
    [SerializeField] private string nombreMision; // Nombre de la misión en el MisionManager
    //
    [SerializeField] private GameObject pisoofalsooZanja; // NPC para el siguiente paso
    private int zonasColocadas = 0;
    private int totalZonas;

    void Start()
    {
        // Verificar igualdad de longitudes
        if (zonasAplicacion.Length != objetosASeguir.Length)
        {
            UnityEngine.Debug.LogError($"Los arrays no tienen la misma longitud. Zonas: {zonasAplicacion.Length}, Objetos: {objetosASeguir.Length}");
        }
        else
        {
            UnityEngine.Debug.Log($"Arrays configurados correctamente. Zonas: {zonasAplicacion.Length}, Objetos: {objetosASeguir.Length}");
        }

        carretillaJugador.SetActive(false);
        // Asegúrate de que las zonas estén inactivas al inicio
        foreach (GameObject zona in zonasAplicacion)
        {
            zona.SetActive(false);
        }


        foreach (GameObject objeto in objetosASeguir)
        {
            objeto.SetActive(false);
        }
        mensajeUI.text = ""; // Limpia el mensaje inicial
        totalZonas=zonasAplicacion.Length;

        //Agregado al sistema de guardado
        //RestaurarProgreso();
        //Finalizado al sistema de guardado

        // Restaurar progreso guardado
        /*if (misionManager != null)
        {
            int zonasCompletadas = misionManager.ObtenerProgresoMision(nombreMision);
            zonasColocadas = zonasCompletadas;
            
            if (zonasColocadas > 0)
            {
                // El jugador ya recogió la mezcla
                mezclaRecogida = true;
                mezclaLista.SetActive(false);
                carretillaJugador.SetActive(true);
                pisoofalsooZanja.SetActive(false);
                //
                foreach (GameObject zona in zonasAplicacion)
                {
                    zona.SetActive(false);
                }
                foreach (GameObject objeto in objetosASeguir)
                {
                    objeto.SetActive(true);
                }
               
            }

            // Activar/Desactivar zonas y objetos según progreso
            for (int i = 0; i < zonasColocadas; i++)
            {

                if (i < zonasAplicacion.Length && i < objetosASeguir.Length)
                {
                    zonasAplicacion[i].SetActive(false);


                    objetosASeguir[i].SetActive(true);

                }

            }

            // Actualizar mensaje y estado de misión



            if (zonasCompletadas == zonasAplicacion.Length)
            {
                mensajeUI.text = "¡Todas las zonas completadas! Procede al siguiente paso.";
                bloque1Flow.CompletarReplantillo();
            }
        }*/
    }
    
    private void RestaurarProgreso()
    {
        zonasColocadas = misionManager.ObtenerProgresoMision(nombreMision);

        if (zonasColocadas > 0)
        {
            mezclaRecogida = true;
            mezclaLista.SetActive(false);
            carretillaJugador.SetActive(true);


            foreach (GameObject zona in zonasAplicacion)
            {
                zona.SetActive(true);
            }
            foreach (GameObject objeto in objetosASeguir)
            {
                objeto.SetActive(true);
            }

            for (int i = 0; i < zonasColocadas; i++)
            {
                if (i < totalZonas && i < objetosASeguir.Length)
                {
                    zonasAplicacion[i].SetActive(false);
                    objetosASeguir[i].SetActive(true);

                }


            }
            if (zonasColocadas >= totalZonas)
            {
                mensajeUI.text = "¡Todas las zonas completadas! Procede al siguiente paso.";
                bloque1Flow.CompletarReplantillo();

            }
        }

    }
    void Update()
    {
        if (mezclaRecogida && Input.GetMouseButtonDown(0))
        {
            DetectarZonaAplicacion();
        }
    }

    public void RecogerMezcla()
    {
        if (!mezclaRecogida)
        {
            UnityEngine.Debug.Log("Mezcla recogida");
            mezclaRecogida = true;
           carretillaJugador.SetActive(true);
            mezclaLista.SetActive(false); // Oculta el objeto de la mezcla

            // Activa las zonas de aplicación
            foreach (GameObject zona in zonasAplicacion)
            {
                zona.SetActive(true);
            }

            mensajeUI.text = "Lleva la mezcla a las zonas marcadas";

        }
    }

    private void DetectarZonaAplicacion()
    {
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2)); // Ray desde el centro
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f)) // Rango de 100 unidades
        {
            if (hit.collider.CompareTag("ZonaAplicacion"))
            {
                int indiceZona = System.Array.IndexOf(zonasAplicacion, hit.collider.gameObject);

                UnityEngine.Debug.Log("Mezcla aplicada en: " + hit.collider.name);

                // Marca la zona como completada
                hit.collider.gameObject.SetActive(false);

                zonasCompletadas++;

                if (indiceZona >= 0 && indiceZona < objetosASeguir.Length)
                {
                    objetosASeguir[indiceZona].SetActive(true);
                }

                misionManager.ActualizarProgresoMision(nombreMision, 1);

                if (zonasColocadas >= totalZonas)
                {
                    UnityEngine.Debug.Log($"Misión '{nombreMision}' completada.");
                }
                // Mensaje de progreso
                //mensajeUI.text = $"Zona completada. Zonas restantes: {zonasAplicacion.Length - zonasCompletadas}";

                // Verifica si todas las zonas están completadas
                if (zonasCompletadas == zonasAplicacion.Length)
                {
                    mensajeUI.text = "¡Todas las zonas completadas! Procede al siguiente paso.";
                    bloque1Flow.CompletarReplantillo();
                }
            }
        }
    }

    private void FinalizarPaso()
    {
        UnityEngine.Debug.Log("Paso de aplicación completado.");
        mensajeUI.text = ""; // Limpia el mensaje
        // Aquí puedes llamar al siguiente paso del flujo
    }
}
