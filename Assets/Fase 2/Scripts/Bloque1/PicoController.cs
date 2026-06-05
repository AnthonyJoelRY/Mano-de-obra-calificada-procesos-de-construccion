using System.Diagnostics;
using UnityEngine;

public class PicoController : MonoBehaviour
{
    [SerializeField] private GameObject punteroCentral; // Puntero central en la pantalla
    [SerializeField] private GameObject retroexcavadora; // Puntero central en la pantalla
    [SerializeField] private GameObject picoJugador; // Pico player
    [SerializeField] private GameObject pico; // Pico player
    [SerializeField] private Camera camaraJugador; // Cámara del jugador
    [SerializeField] private GameObject[] puntosExcavacionPico; // Puntos de excavación para el pico
    
    [SerializeField] private Bloque1Flow bloque1Flow; // Puntos de excavación para el pico
    [SerializeField] private MisionManager misionManager; // Referencia al MisionManager
    [SerializeField] private string nombreMision; // Nombre de la misión en el MisionManager
    private int zonasColocadas = 0;
    private int totalZonas;
    [SerializeField] private float distanciaMaxima = 3f; // Distancia máxima para interactuar con puntos

    private bool tienePico = false; // Indica si el usuario ha recogido el pico

    //
    [Header("Animación")]
    [SerializeField] private Animator picoAnimator; // Referencia al Animator del pico
    
    [SerializeField] private AudioSource picoSonido; // Asigna el clip de audio en el Inspector
    [SerializeField] private GameObject pisoofalsooZanja; // NPC para el siguiente paso

    void Start()
    {
        //
        //picoAnimator.ResetTrigger("picar");
        //picoAnimator.ResetTrigger("picarNone");
        //
        // Asegúrate de que el puntero y los puntos estén desactivados al inicio
        punteroCentral.SetActive(false);
        picoJugador.SetActive(false);
        /*foreach (GameObject punto in puntosExcavacionPico)
        {
            punto.SetActive(false);
        }*/

        totalZonas = puntosExcavacionPico.Length; // Total de excavaciones con pico
                                                  
       //RestaurarProgreso();//Agregado SistemadeGuardado

    }

    private void RestaurarProgreso() 
    {
        if (misionManager != null)
        {
            // Restaurar progreso desde datos guardados
            int zonasCompletadas = misionManager.ObtenerProgresoMision(nombreMision);
            int excavacionesRetroCompletadas = 15; // Total de excavaciones con retroexcavadora

            // Calcula cuántas excavaciones con pico están completadas
            zonasColocadas = Mathf.Clamp(zonasCompletadas - excavacionesRetroCompletadas, 0, totalZonas);

            // Si la misión ya está completada, desactiva todos los puntos
            if (zonasCompletadas >= excavacionesRetroCompletadas + totalZonas)
            {
                foreach (var punto in puntosExcavacionPico)
                {
                    punto.SetActive(false);
                }
                // Activa el pico si está completado
                tienePico = true;
                picoJugador.SetActive(true);
                pico.SetActive(false);
                punteroCentral.SetActive(true);
                pisoofalsooZanja.SetActive(false);
            }
            else if (zonasCompletadas >= excavacionesRetroCompletadas)
            {
                // Activa solo los puntos no completados
                for (int i = 0; i < puntosExcavacionPico.Length; i++)
                {
                    puntosExcavacionPico[i].SetActive(i >= zonasColocadas);
                }

                // Activa el pico automáticamente si hay progreso
                tienePico = true;
                punteroCentral.SetActive(true);
                picoJugador.SetActive(true);
                pico.SetActive(false);
                retroexcavadora.SetActive(false);
                pisoofalsooZanja.SetActive(false);
            }

            // Notificar al sistema de flujo las excavaciones completadas
            for (int i = 0; i < zonasColocadas; i++)
            {
                bloque1Flow.CompletarExcavacionPico();
            }
            /*if (zonasColocadas >= totalZonas)
            {
                bloque1Flow.CompletarExcavacionPico();
            }*/

        }
    }
    void Update()
    {
        // Detecta clic en los puntos de excavación si el jugador tiene el pico
        if (tienePico && Input.GetMouseButtonDown(0)) 
        {
            DetectarPuntoExcavacion();
        }
        else
        {
            picoAnimator.ResetTrigger("picar");
            picoAnimator.SetTrigger("picarNone");
        }

    }

    public void RecogerPico()
    {
        UnityEngine.Debug.Log("Pico recogido.");
        tienePico = true;

        // Activa el puntero y los puntos de excavación
        punteroCentral.SetActive(true);
        picoJugador.SetActive(true);
        retroexcavadora.SetActive(false);


        foreach (GameObject punto in puntosExcavacionPico)
        {
            punto.SetActive(true);
        }
        //mensajeUI.text = "Realiza la escavación en las zonas marcadas";
    }

    private void DetectarPuntoExcavacion()
    {
        //Ray ray = new Ray(punteroCentral.transform.position, punteroCentral.transform.forward);
        //Ray ray = camaraJugador.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2)); // Ray desde el centro
        //RaycastHit hit;
        //UnityEngine.Debug.DrawRay(ray.origin, ray.direction * 100f, Color.red, 2f); // Dibuja el raycast
        // Ray ray = new Ray(camaraJugador.transform.position, camaraJugador.transform.forward);
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
        RaycastHit hit;

        // Dibuja el raycast para depuración
        //UnityEngine.Debug.DrawRay(ray.origin, ray.direction * 5f, Color.red, 2f);
        if (Physics.Raycast(ray, out hit, 5f)) // Rango de 100 unidades
        {
            if (hit.collider.CompareTag("PuntoPico"))
            {
                UnityEngine.Debug.Log("Excavación con pico completada en: " + hit.collider.name);

                //
                picoSonido.Play();
                // Activa la animación del pico (asegúrate de tener configurado un trigger llamado "Excavacion" en el Animator)
                picoAnimator.SetTrigger("picar");
                picoAnimator.ResetTrigger("picarNone");                            
                //
                zonasColocadas++;
                misionManager.ActualizarProgresoMision(nombreMision, 1);

                if (zonasColocadas >= totalZonas)
                {
                    UnityEngine.Debug.Log($"Misión '{nombreMision}' completada.");
                }
                bloque1Flow.CompletarExcavacionPico();
                // Desactiva el punto de excavación
                hit.collider.gameObject.SetActive(false);

                // Puedes notificar al manager si es necesario
                // manager.CompletarExcavacionPico(hit.collider.gameObject);
            }
            
        }
    }
    
}
