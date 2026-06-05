//using UnityEngine;
//using UnityEngine.UI;
//using TMPro;
//using System.Linq;
//using System.Collections;
//using System.Collections.Generic;
//using static System.Net.Mime.MediaTypeNames;
//using UnityStandardAssets.Characters.FirstPerson;


//public class PrepararMezclaController : MonoBehaviour
//{
//    [SerializeField] private GameObject panelPregunta; // Panel con la pregunta
//    [SerializeField] private TextMeshProUGUI textoPregunta; // Texto de la pregunta
//    [SerializeField] private Button botonOpcion1, botonOpcion2, botonOpcion3; // Botones de opciones
//    [SerializeField] private TextMeshProUGUI textoMensaje; // Mensajes para el usuario
//    [SerializeField] private Camera camaraNPC; // Cámara fija para la mezcladora
//    [SerializeField] private Camera camaraJugador; // Cámara del jugador
//    [SerializeField] private GameObject mezclaLista; // Objeto de la mezcla lista
//    [SerializeField] private Fase4Manager fase4Manager; // Objeto de la mezcla lista



//    private bool interactuando = false; // Controla si el usuario está interactuando con el NPC
//    private int opcionCorrecta = 2; // Índice de la opción correcta (1, 2 o 3)

//    void Start()
//    {
//        panelPregunta.SetActive(false);
//        mezclaLista.SetActive(false);
//        camaraNPC.gameObject.SetActive(false);
//    }

//    private void OnTriggerStay(Collider other)
//    {
//        if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.E) && !interactuando)
//        {
//            interactuando = true;
//            IniciarPregunta();
//        }
//    }

//    private void IniciarPregunta()
//    {
//        // Cambiar a la cámara del NPC
//        camaraJugador.gameObject.SetActive(false);
//        camaraNPC.gameObject.SetActive(true);
//        // Mostrar el panel de pregunta
//        panelPregunta.SetActive(true);
//        textoPregunta.text = "¿Cuál es la dosificación correcta para la mezcla?";
//        textoMensaje.text = ""; // Limpia mensajes previos

//        //Cursor.lockState = CursorLockMode.None;
//        //Cursor.visible = true;
//        //fase4Manager.pararJuego(true, 0);
//        Cursor.lockState = CursorLockMode.None;
//        Cursor.visible = true;
//        Time.timeScale = 0f;  // Pausar



//        // Configurar botones
//        botonOpcion1.onClick.RemoveAllListeners();
//        botonOpcion2.onClick.RemoveAllListeners();
//        botonOpcion3.onClick.RemoveAllListeners();

//        botonOpcion1.onClick.AddListener(() => EvaluarRespuesta(1));
//        botonOpcion2.onClick.AddListener(() => EvaluarRespuesta(2));
//        botonOpcion3.onClick.AddListener(() => EvaluarRespuesta(3));
//    }


//    private void EvaluarRespuesta(int opcionElegida)
//    {
//        if (opcionElegida == opcionCorrecta)
//        {
//            textoMensaje.text = "Preparando mezcla...";
//            StartCoroutine(PrepararMezcla());
//        }
//        else
//        {
//            textoMensaje.text = "Respuesta incorrecta. Intenta de nuevo.";
//        }
//    }

//    private IEnumerator PrepararMezcla()
//    {
//        Time.timeScale = 1f;  // Reanudar

//        yield return new WaitForSeconds(3); // Espera 3 segundos

//        // Mostrar mezcla lista
//        mezclaLista.SetActive(true);
//        textoMensaje.text = "¡Mezcla lista!";
//        panelPregunta.SetActive(false);

//        // Cambiar de vuelta a la cámara del jugador
//        camaraNPC.gameObject.SetActive(false);
//        camaraJugador.gameObject.SetActive(true);

//        Cursor.lockState = CursorLockMode.Locked;
//        Cursor.visible = false;

//        //fase4Manager.pararJuego(false, 1);

//        interactuando = false;
//    }
//}

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using static System.Net.Mime.MediaTypeNames;
using UnityStandardAssets.Characters.FirstPerson;
using System.Diagnostics;
public class PrepararMezclaController : MonoBehaviour
{
    [SerializeField] private GameObject panelPregunta; // Panel con la pregunta
    [SerializeField] private TextMeshProUGUI textoPregunta; // Texto de la pregunta
    [SerializeField] private Button botonOpcion1, botonOpcion2, botonOpcion3; // Botones de opciones
    [SerializeField] private TextMeshProUGUI textoMensaje; // Mensajes para el usuario
    [SerializeField] private Camera camaraNPC; // Cámara fija para la mezcladora
    [SerializeField] private Camera camaraJugador; // Cámara del jugador
    [SerializeField] private GameObject mezclaLista; // Objeto de la mezcla lista
    [SerializeField] private GameObject[] zonasFundicion; // Zonas para aplicar la mezcla
    [SerializeField] private string preguntaDosificacion = "¿Cuál es la resistencia correcta para la mezcla?"; // Pregunta dinámica
    [SerializeField] private string[] opcionesDosificacion; // Opciones dinámicas
    [SerializeField] private int opcionCorrecta = 2; // Índice de la opción correcta

    private bool interactuando = false; // Controla si el usuario está interactuando con el NPC
    [Header("Scripts")]
    [SerializeField] private Bloque1Flow bloque1Flow; // Referencia al flujo del bloque
    [SerializeField] private Bloque2Flow bloque2Flow; // Referencia al flujo del bloque
    [SerializeField] private Bloque3Flow bloque3Flow; // Referencia al flujo del bloque
    [SerializeField] private StopGame stopgame; // Referencia al flujo del bloque

    [Header("UI")]
    [SerializeField] private GameObject panelSimulacion; // Mensaje para el usuario
    [SerializeField] private GameObject panelE; // Mensaje para el usuario
    [SerializeField] private TextMeshProUGUI NotiE; // Mensaje para el usuario


    [Header("Animación")]
    [SerializeField] private Animator mezcladoraAnimator; // Referencia al Animator de la mezcladora


    [Header("Práctica Evaluativa")]
    [SerializeField] private TextMeshProUGUI textoPregunta2; // Texto de la pregunta
    [SerializeField] private GameObject panelPracticaEvaluativa; // Panel para práctica evaluativa
    //
    [SerializeField] private string preguntaDosificacion2 = "Escribe la cantidad de resistencia para preparar el replantillo"; // Pregunta dinámica
    //
    [SerializeField] private TMP_InputField inputRespuestaEvaluativa; // Input para respuesta
    [SerializeField] private Button botonEnviarRespuesta; // Botón para enviar respuesta
    [SerializeField] private float rangoMinimoRespuesta = 130f;
    [SerializeField] private float rangoMaximoRespuesta = 150f;

   

    void Start()
    {
        panelPregunta.SetActive(false);
        mezclaLista.SetActive(false);
        camaraNPC.gameObject.SetActive(false);

        foreach (var zona in zonasFundicion)
        {
            zona.SetActive(false); // Asegúrate de que las zonas estén inactivas al inicio
        }
        if (mezcladoraAnimator != null)
        {
            mezcladoraAnimator.enabled = false;
        }
        if (panelPracticaEvaluativa != null)
        {
            panelPracticaEvaluativa.SetActive(false);
        }

        if (botonEnviarRespuesta != null)
        {
            botonEnviarRespuesta.onClick.AddListener(EvaluarRespuestaEvaluativa);
        }
        ValidarReferencias();
    }
    void Update() 
    {
        if (interactuando)
        {
            panelE.SetActive(false);

        }
    }
    void ValidarReferencias()
    {
        // Verificar que todas las referencias estén asignadas
        if (camaraJugador == null) UnityEngine.Debug.LogError("camaraJugador no asignada");
        if (camaraNPC == null) UnityEngine.Debug.LogError("camaraNPC no asignada");
        if (panelPregunta == null) UnityEngine.Debug.LogError("panelPregunta no asignada");
        if (textoPregunta == null) UnityEngine.Debug.LogError("textoPregunta no asignada");
        if (textoMensaje == null) UnityEngine.Debug.LogError("textoMensaje no asignada");
        if (botonOpcion1 == null) UnityEngine.Debug.LogError("botonOpcion1 no asignada");
        if (botonOpcion2 == null) UnityEngine.Debug.LogError("botonOpcion2 no asignada");
        if (botonOpcion3 == null) UnityEngine.Debug.LogError("botonOpcion3 no asignada");
        if (opcionesDosificacion == null || opcionesDosificacion.Length == 0)
            UnityEngine.Debug.LogError("opcionesDosificacion no asignada o vacía");
        if (mezcladoraAnimator == null)
            UnityEngine.Debug.LogError("mezcladoraAnimator no asignada");
    }
    private void OnTriggerEnter(Collider other)
    {
        panelE.SetActive(true);
        NotiE.text = "'E' para interactuar";
    }
    
    private void OnTriggerExit(Collider other)
    {
        panelE.SetActive(false);
        NotiE.text = "";
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.E) && !interactuando)
        {
            interactuando = true;
            IniciarPregunta();
        }
    }

    private void IniciarPregunta()
    {
        panelSimulacion.SetActive(false);   
        // Cambiar a la cámara del NPC
        camaraJugador.gameObject.SetActive(false);
        camaraNPC.gameObject.SetActive(true);

        // Mostrar el panel de pregunta
        panelPregunta.SetActive(true);
        textoPregunta.text = preguntaDosificacion;
        textoMensaje.text = ""; // Limpia mensajes previos

        //Cursor.lockState = CursorLockMode.None;
        //Cursor.visible = true;
        //Time.timeScale = 0f;  // Pausar
        stopgame.pararJuego(true, 0);

        if (NPCBloqueController.miVariableGlobal2)
        {
            textoPregunta2.text = preguntaDosificacion2;

            // Ocultar elementos de práctica guiada
            panelPregunta.SetActive(false);
            botonOpcion1.gameObject.SetActive(false);
            botonOpcion2.gameObject.SetActive(false);
            botonOpcion3.gameObject.SetActive(false);

            // Mostrar panel de práctica evaluativa
            if (panelPracticaEvaluativa != null)
            {
                panelPracticaEvaluativa.SetActive(true);
            }

            // Limpiar input
            if (inputRespuestaEvaluativa != null)
            {
                inputRespuestaEvaluativa.text = "";
            }
        }
        else
        {
            // Modo práctica guiada existente
            botonOpcion1.GetComponentInChildren<UnityEngine.UI.Text>().text = opcionesDosificacion[0];
            botonOpcion2.GetComponentInChildren<UnityEngine.UI.Text>().text = opcionesDosificacion[1];
            botonOpcion3.GetComponentInChildren<UnityEngine.UI.Text>().text = opcionesDosificacion[2];

            botonOpcion1.onClick.RemoveAllListeners();
            botonOpcion2.onClick.RemoveAllListeners();
            botonOpcion3.onClick.RemoveAllListeners();

            botonOpcion1.onClick.AddListener(() => EvaluarRespuesta(1));
            botonOpcion2.onClick.AddListener(() => EvaluarRespuesta(2));
            botonOpcion3.onClick.AddListener(() => EvaluarRespuesta(3));
        }
    }

    private void EvaluarRespuesta(int opcionElegida)
    {
        if (opcionElegida == opcionCorrecta)
        {
            textoMensaje.text = "<color=white>Preparando mezcla...</color>";

            StartCoroutine(PrepararMezcla());
        }
        else
        {
            textoMensaje.text = "<color=white>Respuesta incorrecta. Por favor, revisa el manual de generación de mano de obra calificada para la construcción civil</color>";
            
        }
        /// Asegúrate de que el componente Outline esté configurado
        Outline outline = textoMensaje.GetComponent<Outline>();
        if (outline != null)
        {
            outline.effectColor = Color.white; // Establece el color del contorno a blanco
            outline.effectDistance = new Vector2(3, -10); // Ajusta la distancia del efecto si es necesario
        }
    }
    private void EvaluarRespuestaEvaluativa()
    {
        if (inputRespuestaEvaluativa == null) return;

        string respuestaUsuario = inputRespuestaEvaluativa.text.Trim();

        // Intentar convertir la respuesta a un número
        if (float.TryParse(respuestaUsuario, out float valorRespuesta))
        {

            // Verificar si el valor está dentro del rango
            if (valorRespuesta >= rangoMinimoRespuesta && valorRespuesta <= rangoMaximoRespuesta)
            {
                textoMensaje.text = "<color=white>Preparando mezcla...</color>";
                StartCoroutine(PrepararMezcla());
            }
            else
            {
                textoMensaje.text = $"<color=white>Respuesta incorrecta</color>";
            }
        }
        else
        {
            textoMensaje.text = "<color=white>Por favor, ingresa un valor numérico válido</color>";
        }
    }

    private IEnumerator PrepararMezcla()
    {
        //Time.timeScale = 1f;  // Reanudar
        stopgame.pararJuego(false, 1);
        if (mezcladoraAnimator != null)
        {
            mezcladoraAnimator.enabled = true;
        }

        yield return new WaitForSeconds(3); // Espera 3 segundos
        if (mezcladoraAnimator != null)
        {
            mezcladoraAnimator.enabled = false;
        }
        // Mostrar mezcla lista
        mezclaLista.SetActive(true);
        textoMensaje.text = "<color=yellow>¡Mezcla lista!</color>";
        // Esperar 3 segundos y limpiar el texto
        yield return new WaitForSeconds(3);
        textoMensaje.text = "";

        panelPregunta.SetActive(false);
        panelPracticaEvaluativa.SetActive(false);

        // Cambiar de vuelta a la cámara del jugador
        camaraNPC.gameObject.SetActive(false);
        camaraJugador.gameObject.SetActive(true);

        //Cursor.lockState = CursorLockMode.Locked;
        //Cursor.visible = false;

        interactuando = false;

        panelSimulacion.SetActive(true);
        
        // Activar zonas de fundición
        foreach (var zona in zonasFundicion)
        {
            zona.SetActive(true);
        }

        if (gameObject.name == "NPC mezcla replantillo")
        {
            bloque1Flow.MezclaLista1();
        }
        else if (gameObject.name == "NPC mezcla fundir zapatas")
        {
            bloque1Flow.MezclaLista1();
        }
        else if(gameObject.name == "NPC mezcla fundir Contrapiso")
        {
            bloque1Flow.MezclaLista1();
        }

        else if (gameObject.name == "NPC mezcla fundir tableros")
        {
            bloque2Flow.MezclaLista();
        }
        else
        {
            bloque3Flow.MezclaListas();
            //bloque1Flow.MezclaLista(); // Notifica al flujo del bloque
        }

    }
}
