using System.Diagnostics;
using UnityEngine;
using TMPro;

using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

public class Fase4RetroexcavadoraManager : MonoBehaviour
{
    [SerializeField] private GameObject retroexcavadora; // Objeto de la retroexcavadora
    [SerializeField] private UnityEngine.UI.Image punteroCentral; // Puntero central
    [SerializeField] private Camera retroCamera; // Cámara de la retroexcavadora
    [SerializeField] private GameObject[] puntosExcavacion; // Puntos de excavación

    [Header("Scripts")]
    [SerializeField] private PuntoExcavacionFase4 puntoExcavacionFase4; // Prefab del agujero
    [SerializeField] private Bloque1Flow bloque1Flow;
    [SerializeField] private MisionManager misionManager; // Referencia al MisionManager
    [SerializeField] private string nombreMision; // Nombre de la misión en el MisionManager
    private int zonasColocadas = 0;
    private int totalZonas;
    [SerializeField] private GameObject panelE;
    [SerializeField] private GameObject tierra;
    [SerializeField] private TextMeshProUGUI mensajeUI; // Mensaje para el usuario

    //
    [Header("Animación")]
    [SerializeField] private Animator excavadoraAnimator; // Referencia al Animator del pico
    [SerializeField] private AudioSource excavadoraSonido; // Asigna el clip de audio en el Inspector
    //


    private void Start()
    {
        punteroCentral.gameObject.SetActive(false); // Puntero oculto al inicio
        totalZonas = puntosExcavacion.Length;

        
       RestaurarProgreso();//Agregado SistemadeGuardado


    }
    private void RestaurarProgreso()
    {
        if (misionManager != null)
        {
            // Restaurar el progreso desde Firebase
            //int zonasCompletadas = misionManager.ObtenerProgresoMision(nombreMision);
            MisionesPorBloque[] datosMisiones = misionManager.ObtenerMisionesPorBloque();
            if (datosMisiones != null && datosMisiones.Length > 0)
            {
                misionManager.RestaurarMisiones(datosMisiones);
            }
            int zonasCompletadas = misionManager.ObtenerProgresoMision(nombreMision);

            zonasColocadas = zonasCompletadas;

            // Si la misión está completa, desactivar los puntos de excavación
            if (zonasColocadas >= totalZonas)
            {
                foreach (var punto in puntosExcavacion)
                {
                    punto.SetActive(false); // Desactivar los puntos de excavación
                                            //activarse tieera
                    tierra.SetActive(true);
                    retroexcavadora.SetActive(false);

                    //bloque1Flow.CompletarExcavacion();
                }
                //mensajeUI.text = "Misión completada";
            }
            else
            {
                // Activar los puntos restantes
                for (int i = 0; i < zonasColocadas; i++)
                {
                    puntosExcavacion[i].SetActive(false); // Desactivar los puntos ya excavados

                    if (puntoExcavacionFase4 != null && puntoExcavacionFase4.planoCubridor != null)
                    {
                        puntoExcavacionFase4.planoCubridor.SetActive(false); // Desactiva el plano
                    }

                }
                // 3. Activar la tierra si ya hay progreso
                if (zonasColocadas > 0)
                {
                    tierra.SetActive(true);
                }
            }
            //Completar excavaciones restauradas
            for (int i = 0; i < zonasColocadas; i++)
            {
                bloque1Flow.CompletarExcavacion2();

            }

        }
    }

    private void Update()
    {
        // Verifica si estamos en la retroexcavadora
        if (retroexcavadora.GetComponent<ControllerRetro>().incarRetro)
        {
            ActivarPuntero();
            
           

            // Detectar clic en los puntos de excavación
            if (Input.GetMouseButtonDown(0)) // Clic izquierdo
            {
                DetectarPuntoExcavacion();
             
            
                
            }
            else
            {
                //
                excavadoraAnimator.ResetTrigger("Excavar");
                excavadoraAnimator.SetTrigger("ExcavarNone");
                //
            }
        }
        else
        {
            //panelE.SetActive(false);
            DesactivarPuntero();
        }
        
        if (Input.GetKeyDown(KeyCode.H) && retroexcavadora.GetComponent<ControllerRetro>().incarRetro)
        {
            panelE.SetActive(false);
        }
        
        if (Input.GetKeyDown(KeyCode.F) && retroexcavadora.GetComponent<ControllerRetro>().incarRetro)
        {
            panelE.SetActive(false);
            mensajeUI.text = "Dirígete a los puntos verdes para realizar las excavaciones";
        }
    }

    private void ActivarPuntero()
    {
        punteroCentral.gameObject.SetActive(true); // Activa el puntero
    }

    private void DesactivarPuntero()
    {
        punteroCentral.gameObject.SetActive(false); // Desactiva el puntero
    }

    //private void DetectarPuntoExcavacion()
    //{
    //    Ray ray = retroCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2)); // Ray desde el centro de la pantalla
    //    RaycastHit hit;

    //    if (Physics.Raycast(ray, out hit, 100f)) // Rango de 100 unidades
    //    {
    //        if (hit.collider.CompareTag("PuntoExcavacion"))
    //        {
    //            // Completar el punto de excavación
    //            UnityEngine.Debug.Log("Excavación completada en: " + hit.collider.name);
    //            hit.collider.gameObject.SetActive(false); // Desactiva el punto

    //            // Instancia el agujero
    //            //Instantiate(prefabAgujero, hit.collider.transform.position, Quaternion.identity);
    //        }
    //    }
    //}
    private void DetectarPuntoExcavacion()
    {
        Ray ray = retroCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
        RaycastHit hit;
        //int layerMask = LayerMask.GetMask("Default");
        if (Physics.Raycast(ray, out hit, 100f))
        {
            if (hit.collider.CompareTag("PuntoExcavacion"))
            {
                UnityEngine.Debug.Log("Excavación completada en: " + hit.collider.name);
                //
                //excavadoraSonido.Play();
                excavadoraAnimator.SetTrigger("Excavar");
                excavadoraAnimator.ResetTrigger("ExcavarNone");
                //
                zonasColocadas++;
                misionManager.ActualizarProgresoMision(nombreMision, 1);

                if (zonasColocadas >= totalZonas)
                {
                    UnityEngine.Debug.Log($"Misión '{nombreMision}' completada.");
                }
                // Busca el plano cubridor en el punto de excavación
                //puntoExcavacionFase4 puntoScript = hit.collider.GetComponent<PuntoExcavacionFase4>();
                if (puntoExcavacionFase4 != null && puntoExcavacionFase4.planoCubridor != null)
                {
                    puntoExcavacionFase4.planoCubridor.SetActive(false); // Desactiva el plano
                }

                //activarse tieera
                tierra.SetActive(true);
                bloque1Flow.CompletarExcavacion();


                // Notifica al manager
                hit.collider.gameObject.SetActive(false); // Desactiva el punto
                //manager.CompletarExcavacion(hit.collider.gameObject);
            }
            
        }
    }
}
