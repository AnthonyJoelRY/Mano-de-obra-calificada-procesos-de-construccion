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

public class AplicarMezclaControllerBloque3 : MonoBehaviour
{
    [Header("Zonas y Objetos")]
    [SerializeField] private GameObject mezclaLista; // Objeto de la mezcla lista
    [SerializeField] private GameObject[] zonasAplicacion; // Zonas donde se aplica la mezcla
    [SerializeField] private GameObject[] objetosMezcla; // Objetos a mostrar después de aplicar la mezcla
    [SerializeField] private TextMeshProUGUI mensajeUI; // Mensajes al usuario
    [SerializeField] private GameObject[] encofrados; // Zonas donde se aplica la mezcla
    [SerializeField] private GameObject[] encofrados2; // Zonas donde se aplica la mezcla

    [Header("Flujo del Bloque")]
    [SerializeField] private Bloque3Flow bloque3Flow; // Referencia al flujo del bloque

    private bool mezclaRecogida = false; // Indica si la mezcla fue recogida
    private int zonasCompletadas = 0; // Cuenta las zonas completadas

    [SerializeField] private bool mezclaEstadoVigas; // Referencia pa saber si es viga o losa

    [Header("MISION")]
    [SerializeField] private MisionManager misionManager; // Referencia al MisionManager

    [SerializeField] private string mision = "Hormigon en vigas y losa";
    [SerializeField] private GameObject mangueraJugador; // Manguera player

    //Agregado
    public int num8;
    public bool mision8Control;
    public bool vigas;
    public bool couroutineStarted8;
    private FireBaseControllerMisiones fireBaseControllerMisiones;
    //
    // Actividades de todas las misiones
    //public string excavacionesTerreno;
    //public string replantillo;
    //public string armaduraAcero;
    //public string tablerosEncofrado;
    //public string hormigonSuelo;
    //public string colocacionTableros;
    //public string hormigonColumnas;
    public string puntalesVigasLosa;
    public string armaduraHierro;
    public string encofradoVigas;
    public string hormigonVigasLosa;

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
        foreach (GameObject zona in zonasAplicacion)
        {
            zona.SetActive(false);
        }


        foreach (GameObject objeto in objetosMezcla)
        {
            objeto.SetActive(false);
        }
        mensajeUI.text = "";
    }

    private void DesactivarZonasYObjetos()
    {
        foreach (var zona in zonasAplicacion) zona.SetActive(false);
        foreach (var objeto in objetosMezcla) objeto.SetActive(false);
    }

    public void RecogerMezcla()
    {
        mezclaRecogida = true;
        mezclaLista.SetActive(true);
        mangueraJugador.SetActive(true);
        mensajeUI.text = "Manguera de mezcla recogida. Aplica la mezcla en las zonas marcadas";
        foreach (var zona in zonasAplicacion) zona.SetActive(true); // Activa las zonas
    }

    void Update()
    {
        if (mezclaRecogida && Input.GetMouseButtonDown(0))
        {
            DetectarZonaAplicacion();
        }
    }

    private void DetectarZonaAplicacion()
    {
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f))
        {
            if (hit.collider.CompareTag("ZonaAplicacion"))
            {
                int indiceZona = System.Array.IndexOf(zonasAplicacion, hit.collider.gameObject);

                if (indiceZona >= 0)
                {
                    hit.collider.gameObject.SetActive(false); // Desactiva la zona
                    objetosMezcla[indiceZona].SetActive(true); // Activa el objeto correspondiente
                    zonasCompletadas++;

                    mensajeUI.text = $"Zona completada. Zonas restantes: {zonasAplicacion.Length - zonasCompletadas}";
                    misionManager.ActualizarProgresoMision(mision, 1);

                    if (zonasCompletadas == zonasAplicacion.Length)
                    {
                        mensajeUI.text = "¡Todas las zonas completadas! Procede al siguiente paso";
                        //
                        FinalizarAplicacion();
                    }
                }
            }
        }
    }

    private void FinalizarAplicacion()
    {
        
        foreach (GameObject encofrado in encofrados)
        {
            if (encofrado != null)  // Verificación de seguridad
            {
                encofrado.SetActive(false);
            }
        }
        foreach (GameObject encofrado2 in encofrados2)
        {
            if (encofrado2 != null)  // Verificación de seguridad
            {
                encofrado2.SetActive(false);
            }
        }
        mezclaRecogida = false; // Resetea el estado de la mezcla
        if (mezclaEstadoVigas)
        {
            bloque3Flow.CompletarFundicionVigas();
        }
        else
        {
            StartCoroutine(CorrutinaMision8());
            bloque3Flow.CompletarFundicionLosa();
        }

        //bloque3Flow.CompletarFundicion(); // Notifica al flujo del bloque
    }


    //Agregado Finalizado
    private IEnumerator CorrutinaMision8()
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
        FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_8", misiones =>
        {
            if (misiones.ContainsKey($"intento{misiones.Last().Value.id.ToString("D4")}"))
            {
                fireBaseControllerMisiones.UpdateData(misiones.Last().Value.id, "Mision_8", "Encofrado de vigas y losa", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 37, "Excavaciones", 37, null, null, null, null, null, null, null, null, null, "26", "22", "22", "23");
                //fireBaseControllerMisiones.UpdateData(misiones.Last().Value.id, "Mision_8", "Encofrado de vigas y losa", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 37, "Excavaciones", 37, null, null, "37", "15", "15", "15", "38", "15", "15", "26", "22", "22", "23");
                //fireBaseControllerMisiones.UpdateData(misiones.Last().Value.id, "Mision_8", "Encofrado de vigas y losa", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 37, "Excavaciones", 37, null, null, null, null, null, null, null, null, null, "26/26", "22/22", "22/22", "23/23");
                fireBaseControllerMisiones.UpdateDataMisiones(misiones.Last().Value.id, "Mision_8", "Encofrado de vigas y losa", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Finalizado", () => { });
                fireBaseControllerMisiones.ChangeStatusPlayerProgress();
            }


        });

        //}

        yield return null;
        //yield return new WaitForSeconds(sec);

    }

    

    private void GrabarProgresoDB()
    {
        if (bloque3Flow.puedeGuardar) // Verifica si el guardado está permitido
        {
            //UnityEngine.Debug.Log("Grabar Punto guardado ingreso");
            if (!vigas)
            {
                //puntalesVigasLosa = MisionManager.Instance.PuntalesVigasLosa;
                //armaduraHierro = MisionManager.Instance.ArmaduraHierro;
                // encofradoVigas = MisionManager.Instance.EncofradoVigas;
                //hormigonVigasLosa = MisionManager.Instance.HormigonVigasLosa;
                // Obtener el progreso actual y total de la misión
                int progresoPuntalesVigasLosa = misionManager.ObtenerProgresoActualMision("Puntales para vigas y losa");
                int totalPuntalesVigasLosa = misionManager.ObtenerTotalMision("Puntales para vigas y losa");
                int progresoArmaduraHierro = misionManager.ObtenerProgresoActualMision("Armadura de hierro");
                int totalArmaduraHierro = misionManager.ObtenerTotalMision("Armadura de hierro");
                int progresoEncofradoVigas = misionManager.ObtenerProgresoActualMision("Encofrado de vigas");
                int totalEncofradoVigas = misionManager.ObtenerTotalMision("Encofrado de vigas");
                int progresoHormigonVigasLosa = misionManager.ObtenerProgresoActualMision("Hormigon en vigas y losa");
                int totalHormigonVigasLosa = misionManager.ObtenerTotalMision("Hormigon en vigas y losa");

                // Verificar si la misión está completada
                bool misionCompletada = (progresoPuntalesVigasLosa >= totalPuntalesVigasLosa) &&
                                        (progresoArmaduraHierro >= totalArmaduraHierro) &&
                                        (progresoEncofradoVigas >= totalEncofradoVigas) &&
                                        (progresoHormigonVigasLosa >= totalHormigonVigasLosa);
                //GameObject gameObject = new GameObject();
                if (!misionCompletada) // Verifica si la misión no está completada
                {
                    puntalesVigasLosa = misionManager.ObtenerProgresoMisionF2("Puntales para vigas y losa").ToString();
                    armaduraHierro = misionManager.ObtenerProgresoMisionF2("Armadura de hierro").ToString();
                    encofradoVigas = misionManager.ObtenerProgresoMisionF2("Encofrado de vigas").ToString();
                    hormigonVigasLosa = misionManager.ObtenerProgresoMisionF2("Hormigon en vigas y losa").ToString();

                    fireBaseControllerMisiones.UpdateStatusDataRetos("Mision_8", "Encofrado de vigas y losa", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Sesión caducada", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 37, "Excavaciones", 37, null, null, null, null, null, null, null, null, null, puntalesVigasLosa, armaduraHierro, encofradoVigas, hormigonVigasLosa, gameObject);
                }
                //

                
                fireBaseControllerMisiones.OnPointControlSaveDataF2(gameObject); // Guarda el punto de guardado
                fireBaseControllerMisiones.UpdateStatusData(gameObject); // Marca la sesión como "Sesión caducada"
            }
        }
    }

    private void OnDestroy()
    {
        if (bloque3Flow.puedeGuardar) // Verifica si el guardado está permitido
        {
            //UnityEngine.Debug.Log("Grabar Punto guardado Metodo");
            GrabarProgresoDB();
        }
    }
}
