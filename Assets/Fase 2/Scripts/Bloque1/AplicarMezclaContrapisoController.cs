using UnityEngine;
using TMPro;
using System.Diagnostics;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;
using System.Net.Mime;
using System.Collections;
using System.Diagnostics;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using FirebaseWebGL.Examples.Utils;
using FirebaseWebGL.Scripts.Objects;
public class AplicarMezclaContrapisoController : MonoBehaviour
{
    [SerializeField] private GameObject[] zonasContrapiso; // Zonas donde se aplica la mezcla
    [SerializeField] private GameObject[] objetosContrapiso; // Objetos a activar 
    [SerializeField] private TMPro.TextMeshProUGUI mensajeUI; // Mensajes para el usuario
    [SerializeField] private MisionManager misionManager; // Referencia al MisionManager
    [SerializeField] private string mision;
    [SerializeField] private GameObject carretillaJugador; // Carretilla player
    [SerializeField] private GameObject[] encofradoS; // Zonas donde se aplica la mezcla

    

    private bool mezclaRecogida = false;
    private int zonasCompletadas = 0;

    [SerializeField] private Bloque1Flow bloque1Flow; // Referencia al flujo del bloque

    //Agregado
    public int num6;
    public bool mision6Control;
    public bool excavacion;
    public bool couroutineStarted6;
    private FireBaseControllerMisiones fireBaseControllerMisiones;
    //
    // Actividades de todas las misiones Retos
    private int bloqueIdMision = 1; // Bloque de esta misión
    public string excavacionesTerreno;
    public string replantillo;
    public string armaduraAcero;
    public string tablerosEncofrado;
    public string hormigonSuelo;
    string estadoMision; // Declarar la variable
    //

    [SerializeField] public ControladorDatosJuego ctrlDatosJuego;
    void Awake()
    {
        //npcbloqueController = GameObject.Find("Mision1").GetComponent<NPCBloqueController>();
        //aplicarMezclaContrapisoController = GameObject.Find("bloque1").GetComponent<AplicarMezclaContrapisoController>();
        //npcBloqueController = GameObject.Find("NPC").GetComponent<NPCBloqueController>();
        fireBaseControllerMisiones = GameObject.Find("ControllerMisionesFirebase").GetComponent<FireBaseControllerMisiones>();
        //ControlGuardadoJugadorPendiente();
    }
    void Start()
    {
        carretillaJugador.SetActive(false);
        // Desactivar zonas al inicio
        foreach (GameObject zona in zonasContrapiso)
        {
            zona.SetActive(false);
        }

        // Desactivar objetos al inicio
        foreach (GameObject objeto in objetosContrapiso)
        {
            objeto.SetActive(false);
        }

        mensajeUI.text = "";
    }

    public void RecogerMezcla()
    {
        if (!mezclaRecogida)
        {
            
            mezclaRecogida = true;
            carretillaJugador.SetActive(true);
            mensajeUI.text = "Carretilla recogida. Aplica la mezcla en las zonas marcadas";

            foreach (GameObject zona in zonasContrapiso)
            {
                zona.SetActive(true);
            }
            //excavacion = true;
        }
    }

    void Update()
    {
        if (mezclaRecogida && Input.GetMouseButtonDown(0))
        {
            
            DetectarZonaContrapiso();
            
        }

        /*if (excavacion && !mision6Control)
        {
            UnityEngine.Debug.Log("Excavación completada detectada en Bloque1Flow. Procediendo con la siguiente fase.");

            // Ahora llamamos a CompletarFundicionContrapiso solo cuando excavacion es true

            if (!couroutineStarted6)
            {
                //CompletarFundicionContrapiso();
                UnityEngine.Debug.Log("Ejecución del guavvvrdado");
                FinalizarPaso();
                StartCoroutine(CorrutinaMision6());
            }
        }*/
    }

    private void DetectarZonaContrapiso()
    {
       
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f))
        {
            
            if (hit.collider.CompareTag("ZonaContrapiso"))
            {
                
                // Encuentra el índice de la zona actual
                int indiceZona = System.Array.IndexOf(zonasContrapiso, hit.collider.gameObject);

                UnityEngine.Debug.Log($"Mezcla aplicada en: {hit.collider.name}");

                hit.collider.gameObject.SetActive(false);
                zonasCompletadas++;
                
                // Activa el objeto correspondiente a esta zona
                if (indiceZona >= 0 && indiceZona < objetosContrapiso.Length)
                {
                    
                    objetosContrapiso[indiceZona].SetActive(true);
                    
                }

                //mensajeUI.text = $"Zona completada. Zonas restantes: {zonasContrapiso.Length - zonasCompletadas}";
                misionManager.ActualizarProgresoMision(mision, 1);

                if (zonasCompletadas == zonasContrapiso.Length)
                {
                   
                    mensajeUI.text = "¡Todas las zonas completadas! Procede al siguiente paso.";

                    // Aquí activamos la variable excavacion solo cuando TODAS las zonas estén listas
                    //excavacion = true;
                    // UnityEngine.Debug.Log("Todas las zonas del contrapiso completadas. Excavación activada.");
                    UnityEngine.Debug.Log(excavacion);
                    StartCoroutine(CorrutinaMision6());
                    FinalizarPaso();
                    
                }
            }
           
        }
        
    }

    private void FinalizarPaso()
    {
       
        foreach (GameObject encofrado in encofradoS)
        {
            if (encofrado != null)  // Verificación de seguridad
            {
                encofrado.SetActive(false);
                
            }
            
        }
        
        UnityEngine.Debug.Log("Contrapiso completado. A continuacion realiza el test");
        mensajeUI.text = "";
        //excavacion = true;
        //bloque1Flow.CompletarFundicionContrapiso();
        bloque1Flow.CompletarFundicionContrapiso();
    }


    //Agregado Finalizado
    public IEnumerator CorrutinaMision6()
    {
        UnityEngine.Debug.Log(num6);
        UnityEngine.Debug.Log("Ejecución del guardadoMision");
       // couroutineStarted6 = true;
        
        //num6++;

        //couroutineStarted6 = false;
        //UnityEngine.Debug.Log(num6);
        //if (num6 == 2)
        //{
            UnityEngine.Debug.Log(num6);
            UnityEngine.Debug.Log("Ejecución del guardadoMision6");
            FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_6", misiones =>
            {
                if (misiones.ContainsKey($"intento{misiones.Last().Value.id.ToString("D4")}"))
                {
                    fireBaseControllerMisiones.UpdateData(misiones.Last().Value.id, "Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 37, "Excavaciones", 37, null, null, "37", "15", "15", "15", "38",null,null,null,null,null,null);
                    //fireBaseControllerMisiones.UpdateData(misiones.Last().Value.id, "Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 37, "Excavaciones", 37, null, null, "37/37", "15/15", "15/15", "15/15", "38/38", null, null, null, null, null, null);
                    fireBaseControllerMisiones.UpdateDataMisiones(misiones.Last().Value.id, "Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Finalizado", () => { });
                    fireBaseControllerMisiones.ChangeStatusPlayerProgress();
                }
            });
        
        //}
        
        yield return null;
        //yield return new WaitForSeconds(sec);

    }

    /*private void GrabarProgresoDB()
    {
        UnityEngine.Debug.Log("Grabar Punto guardado ingreso");
        if (!excavacion)
        {

            fireBaseControllerMisiones.OnPointControlSaveDataF2(gameObject); // Guarda el punto de guardado
            fireBaseControllerMisiones.UpdateStatusData(gameObject); // Marca la sesión como "Sesión caducada"
        }
    }*/


    public void GrabarProgresoDB()    {        if (bloque1Flow.puedeGuardar) // Verifica si el guardado está permitido
        {
            UnityEngine.Debug.Log("Grabar Punto guardado ingreso");            if (!excavacion)            {
                // Obtener el progreso actual y total de la misión
                int progresoExcavaciones = misionManager.ObtenerProgresoActualMision("Excavaciones de terreno");
                int totalExcavaciones = misionManager.ObtenerTotalMision("Excavaciones de terreno");
                int progresoReplantillo = misionManager.ObtenerProgresoActualMision("Replantillo");
                int totalReplantillo = misionManager.ObtenerTotalMision("Replantillo");
                int progresoArmaduraAcero = misionManager.ObtenerProgresoActualMision("Armadura de acero");
                int totalArmaduraAcero = misionManager.ObtenerTotalMision("Armadura de acero");
                int progresoTablerosEncofrado = misionManager.ObtenerProgresoActualMision("Tableros de encofrado");
                int totalTablerosEncofrado = misionManager.ObtenerTotalMision("Tableros de encofrado");
                int progresoHormigonSuelo = misionManager.ObtenerProgresoActualMision("Hormigon en suelo");
                int totalHormigonSuelo = misionManager.ObtenerTotalMision("Hormigon en suelo");
                // Verificar si la misión está completada
                bool misionCompletada = (progresoExcavaciones >= totalExcavaciones) &&
                                        (progresoReplantillo >= totalReplantillo) &&
                                        (progresoArmaduraAcero >= totalArmaduraAcero) &&
                                        (progresoTablerosEncofrado >= totalTablerosEncofrado) &&
                                        (progresoHormigonSuelo >= totalHormigonSuelo);
                GameObject gameObject = new GameObject();
                if (!misionCompletada) // Verifica si la misión no está completada
                {
                    excavacionesTerreno = misionManager.ObtenerProgresoMisionF2("Excavaciones de terreno");
                    replantillo = misionManager.ObtenerProgresoMisionF2("Replantillo").ToString();
                    armaduraAcero = misionManager.ObtenerProgresoMisionF2("Armadura de acero").ToString();
                    tablerosEncofrado = misionManager.ObtenerProgresoMisionF2("Tableros de encofrado").ToString();
                    hormigonSuelo = misionManager.ObtenerProgresoMisionF2("Hormigon en suelo").ToString();

                    fireBaseControllerMisiones.UpdateStatusDataRetos("Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Sesión caducada", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 37, "Excavaciones", 37, null, null, excavacionesTerreno, replantillo, armaduraAcero, tablerosEncofrado, hormigonSuelo, null, null, null, null, null, null, gameObject);
                }
                //
                                UnityEngine.Debug.Log("Vamos a probar el guardado");                               //fireBaseControllerMisiones.UpdateStatusDataRetos("Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Sesión caducada", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 37, "Excavaciones", 37, null, null, excavacionesTerreno, replantillo, armaduraAcero, tablerosEncofrado, hormigonSuelo, null, null, null, null, null, null, gameObject);                //fireBaseControllerMisiones.UpdateStatusDataRetos("Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), estadoMision, DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 37, "Excavaciones", 37, null, null, excavacionesTerreno, replantillo, armaduraAcero, tablerosEncofrado, hormigonSuelo, null, null, null, null, null, null, gameObject);                fireBaseControllerMisiones.OnPointControlSaveDataF2(gameObject); // Guarda el punto de guardado
                fireBaseControllerMisiones.UpdateStatusData(gameObject); // Marca la sesión como "Sesión caducada"
                ctrlDatosJuego.GuardarDatos();

            }        }    }
    private void OnDestroy()
    {
        if (bloque1Flow.puedeGuardar) // Verifica si el guardado está permitido
        {
            UnityEngine.Debug.Log("Grabar Punto guardado Metodo");
            GrabarProgresoDB();
        }
    }

    

}
