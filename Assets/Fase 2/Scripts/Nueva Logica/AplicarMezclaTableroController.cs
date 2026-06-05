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

public class AplicarMezclaTableroController : MonoBehaviour
{
    [Header("Zonas y Objetos")]
    [SerializeField] private GameObject mezclaLista; // Objeto de la mezcla lista
    [SerializeField] private GameObject[] zonasFundicion; // Zonas para aplicar mezcla
    [SerializeField] private GameObject[] objetosFundicion; // Objetos que se activan tras aplicar mezcla
    [SerializeField] private GameObject[] objetosADesactivar;
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI mensajeUI; // Mensajes para el jugador

    [Header("Flujo del Bloque")]
    [SerializeField] private Bloque2Flow bloque2Flow; // Referencia al flujo del bloque

    private bool mezclaRecogida = false;
    private int zonasCompletadas = 0;

    [SerializeField] private MisionManager misionManager; // Referencia al MisionManager
    [SerializeField] private string mision;
    [SerializeField] private GameObject mangueraJugador; // Manguera player

    //Agregado
    public int num7;
    public bool mision7Control;
    public bool columnas;
    public bool couroutineStarted7;
    private FireBaseControllerMisiones fireBaseControllerMisiones;
    //
    //Actividades de todas las misiones
    //public string excavacionesTerreno;
    //public string replantillo;
    //public string armaduraAcero;
    //public string tablerosEncofrado;
    //public string hormigonSuelo;
    public string colocacionTableros;
    public string hormigonColumnas;
    //public string puntalesVigasLosa;
    //public string armaduraHierro;
    //public string encofradoVigas;
    //public string hormigonVigasLosa;

    //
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
        mangueraJugador.SetActive(false);
        foreach (var zona in zonasFundicion)
        {
            zona.SetActive(false);
        }

        foreach (var objeto in objetosFundicion)
        {
            objeto.SetActive(false);
        }

        mensajeUI.text = "";
    }

    public void RecogerMezcla()
    {
        mezclaRecogida = true;
        //mezclaLista.SetActive(true);
        mangueraJugador.SetActive(true);
        mensajeUI.text = "Manguera de mezcla recogida. Aplica la mezcla en las zonas marcadas";

        foreach (var zona in zonasFundicion)
        {
            zona.SetActive(true);
        }
    }

    void Update()
    {
        if (mezclaRecogida && Input.GetMouseButtonDown(0))
        {
            DetectarZonaFundicion();
        }
    }

    private void DetectarZonaFundicion()
    {
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f))
        {
            if (hit.collider.CompareTag("ZonaFundicion"))
            {
                int indiceZona = System.Array.IndexOf(zonasFundicion, hit.collider.gameObject);
                zonasCompletadas++;

                hit.collider.gameObject.SetActive(false);
                if (indiceZona >= 0 && indiceZona < objetosFundicion.Length)
                {
                    objetosFundicion[indiceZona].SetActive(true);
                    if (indiceZona < objetosADesactivar.Length)
                    {
                        objetosADesactivar[indiceZona].SetActive(false);
                    }
                }

                mensajeUI.text = $"Zona completada. Restantes: {zonasFundicion.Length - zonasCompletadas}";
                misionManager.ActualizarProgresoMision(mision, 1);

                if (zonasCompletadas == zonasFundicion.Length)
                {
                    mensajeUI.text = "¡Todas las zonas completadas!";
                    StartCoroutine(CorrutinaMision7());
                    FinalizarFundicion();
                }
            }
        }
    }

    private void FinalizarFundicion()
    {
        mensajeUI.text = ""; // Limpia mensajes
        bloque2Flow.CompletarDosificacion();
    }


    //Agregado Finalizado
    private IEnumerator CorrutinaMision7()
    {
        //UnityEngine.Debug.Log(num6);
        //UnityEngine.Debug.Log("Ejecución del guardadoMision");
        // couroutineStarted6 = true;

        //num6++;

        //couroutineStarted6 = false;
        //UnityEngine.Debug.Log(num6);
        //if (num6 == 2)
        //{
        //UnityEngine.Debug.Log(num6);
        //UnityEngine.Debug.Log("Ejecución del guardadoMision6");
        FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_7", misiones =>
        {
            if (misiones.ContainsKey($"intento{misiones.Last().Value.id.ToString("D4")}"))
            {
                fireBaseControllerMisiones.UpdateData(misiones.Last().Value.id, "Mision_7", "Encofrado de columnas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 37, "Excavaciones", 37, null, null, null, null, null, null, null, "15", "15", null, null, null, null);
                //fireBaseControllerMisiones.UpdateData(misiones.Last().Value.id, "Mision_7", "Encofrado de columnas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 37, "Excavaciones", 37, null, null, "37", "15", "15", "15", "38", "15", "15", null, null, null, null);
                //fireBaseControllerMisiones.UpdateData(misiones.Last().Value.id, "Mision_7", "Encofrado de columnas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 37, "Excavaciones", 37, null, null, null, null, null, null, null, "15/15", "15/15", null, null, null, null);
                fireBaseControllerMisiones.UpdateDataMisiones(misiones.Last().Value.id, "Mision_7", "Encofrado de columnas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Finalizado", () => { });
                fireBaseControllerMisiones.ChangeStatusPlayerProgress();
            }

        });

        //}

        yield return null;
        //yield return new WaitForSeconds(sec);

    }


    private void GrabarProgresoDB()
    {
        if (bloque2Flow.puedeGuardar) // Verifica si el guardado está permitido
        {
            //UnityEngine.Debug.Log("Grabar Punto guardado ingreso");
            if (!columnas)
            {
                // Obtener el progreso actual y total de la misión
                int progresoColocacionTableros = misionManager.ObtenerProgresoActualMision("Colocacion de tableros");
                int totalColocacionTableros = misionManager.ObtenerTotalMision("Colocacion de tableros");
                int progresoHormigonColumnas = misionManager.ObtenerProgresoActualMision("Hormigon de columnas");
                int totalHormigonColumnas = misionManager.ObtenerTotalMision("Hormigon de columnas");

                // Verificar si la misión está completada
                bool misionCompletada = (progresoColocacionTableros >= totalColocacionTableros) &&
                                        (progresoHormigonColumnas >= totalHormigonColumnas);

                //GameObject gameObject = new GameObject();
                if (!misionCompletada) // Verifica si la misión no está completada
                {
                    colocacionTableros = misionManager.ObtenerProgresoMisionF2("Colocacion de tableros").ToString();
                    hormigonColumnas = misionManager.ObtenerProgresoMisionF2("Hormigon de columnas").ToString();
                    fireBaseControllerMisiones.UpdateStatusDataRetos("Mision_7", "Encofrado de columnas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Sesión caducada", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 37, "Excavaciones", 37, null, null, null, null, null, null, null, colocacionTableros, hormigonColumnas, null, null, null, null, gameObject);
                }

                
                //colocacionTableros = MisionManager.Instance.ColocacionTableros;
                //hormigonColumnas = MisionManager.Instance.HormigonColumnas;
                //fireBaseControllerMisiones.UpdateStatusDataRetos("Mision_7", "Encofrado de columnas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Sesión caducada", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 37, "Excavaciones", 37, null, null, excavacionesTerreno, replantillo, armaduraAcero, tablerosEncofrado, hormigonSuelo, colocacionTableros, hormigonColumnas, null, null, null, null, gameObject);
                

                fireBaseControllerMisiones.OnPointControlSaveDataF2(gameObject); // Guarda el punto de guardado
                fireBaseControllerMisiones.UpdateStatusData(gameObject); // Marca la sesión como "Sesión caducada"
            }
        }
    }

    private void OnDestroy()
    {
        if (bloque2Flow.puedeGuardar) // Verifica si el guardado está permitido
        {
            //UnityEngine.Debug.Log("Grabar Punto guardado Metodo");
            GrabarProgresoDB();
        }
    }
}
