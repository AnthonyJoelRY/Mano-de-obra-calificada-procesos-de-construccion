using UnityEngine;
using TMPro;
using System.Diagnostics;

public class AplicarMezclaFundicionController : MonoBehaviour
{
    [SerializeField] private GameObject mezclaLista; // Objeto de la mezcla lista
    [SerializeField] private GameObject[] zonasFundicion; // Zonas donde se aplica la mezcla
    [SerializeField] private GameObject[] objetosFundicion; // Objetos a activar cuando se desactiven zonas
    [SerializeField] private TMPro.TextMeshProUGUI mensajeUI; // Mensajes para el usuario
    [SerializeField] private Bloque1Flow bloque1Flow; // Referencia al flujo del bloque
    [SerializeField] private MisionManager misionManager; // Referencia al MisionManager
    [SerializeField] private string mision;
    [SerializeField] private GameObject carretillaJugador; // Carretilla player

    private bool mezclaRecogida = false; // Indica si la mezcla ha sido recogida
    private int zonasCompletadas = 0; // Contador de zonas completadas

    void Start()
    {
        carretillaJugador.SetActive(false);
        // Asegúrate de que las zonas estén inactivas al inicio
        foreach (GameObject zona in zonasFundicion)
        {
            zona.SetActive(false);
        }

        // Desactiva los objetos de fundición al inicio
        foreach (GameObject objeto in objetosFundicion)
        {
            objeto.SetActive(false);
        }

        mensajeUI.text = ""; // Limpia mensajes iniciales

        //Agregado al sistema de guardado
        //RestaurarProgreso();
        //Finalizado al sistema de guardado
    }

    private void RestaurarProgreso()
    {
        zonasCompletadas = misionManager.ObtenerProgresoMision(mision);
        
        if (zonasCompletadas > 0)
        {
            mezclaRecogida = true;
            carretillaJugador.SetActive(true);
            //tieneEstructura = true;
            //cadenazapata.SetActive(false);
            mezclaLista.SetActive(false);
            foreach (GameObject zona in zonasFundicion)
            {
                zona.SetActive(true);
            }
            foreach (GameObject objeto in objetosFundicion)
            {
                objeto.SetActive(false);
            }
        }

       

        for (int i = 0; i < zonasCompletadas; i++)
        {
            if (i < zonasFundicion.Length && i < objetosFundicion.Length)
            {
                zonasFundicion[i].SetActive(false);
                objetosFundicion[i].SetActive(true);
                //cadenazapata.SetActive(false);
            }
        }


        if (zonasCompletadas == zonasFundicion.Length)
        {
            mensajeUI.text = "¡Todas las zonas completadas! Procede al siguiente paso.";
            FinalizarPaso();
        }


    }

    public void RecogerMezcla()
    {
        if (!mezclaRecogida)
        {
            mezclaRecogida = true;
            carretillaJugador.SetActive(true);
            mezclaLista.SetActive(false); // Oculta el objeto de la mezcla

            mensajeUI.text = "Carretilla recogida. Aplica la mezcla en las zonas marcadas";
            // Activa las zonas de fundición
            foreach (GameObject zona in zonasFundicion)
            {
                zona.SetActive(true);
            }
        }
    }

    void Update()
    {
        if (mezclaRecogida && Input.GetMouseButtonDown(0)) // Detectar clic izquierdo
        {
            DetectarZonaFundicion();
        }
    }

    private void DetectarZonaFundicion()
    {
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2)); // Ray desde el centro
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 100f)) // Rango de 100 unidades
        {
            if (hit.collider.CompareTag("ZonaFundicion"))
            {
                // Encuentra el índice de la zona que se está desactivando
                int indiceZona = System.Array.IndexOf(zonasFundicion, hit.collider.gameObject);

                UnityEngine.Debug.Log($"Mezcla aplicada en: {hit.collider.name}");

                // Marca la zona como completada
                hit.collider.gameObject.SetActive(false);
                zonasCompletadas++;

                // Activa el objeto correspondiente a esta zona
                if (indiceZona >= 0 && indiceZona < objetosFundicion.Length)
                {
                    objetosFundicion[indiceZona].SetActive(true);
                }

                // Actualiza el mensaje de progreso
                //mensajeUI.text = $"Zona completada. Zonas restantes: {zonasFundicion.Length - zonasCompletadas}";
                misionManager.ActualizarProgresoMision(mision, 1);

                // Verifica si todas las zonas están completadas
                if (zonasCompletadas == zonasFundicion.Length)
                {
                    mensajeUI.text = "¡Todas las zonas completadas! Procede al siguiente paso.";
                    FinalizarPaso();
                }
            }
        }
    }

    private void FinalizarPaso()
    {
        UnityEngine.Debug.Log("Fundición de zapatas completada.");
        mensajeUI.text = ""; // Limpia mensajes
        bloque1Flow.CompletarFuncionZapatas();
    }
}