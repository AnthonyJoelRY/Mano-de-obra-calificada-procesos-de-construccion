using UnityEngine;
using TMPro;
using System.Linq;
using static System.Net.Mime.MediaTypeNames;
using System.Net.Mime;
using System.Collections;
using System.Diagnostics;
using System.Collections;
using System.Collections.Generic;
using FirebaseWebGL.Examples.Utils;
using FirebaseWebGL.Scripts.Objects;

public class Bloque3Flow : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI mensajeUI; // Mensaje para el usuario

    [Header("Controladores")]
    //[SerializeField] private ColocarMaterialesControllerBloque3 colocarMaterialesController; // Controlador para puntales, estructuras y tableros
    [SerializeField] private TestBloque1Controller testController; // Controlador del test
    [SerializeField] private NPCBloqueController NPCbloquesController; // Objeto de la retroexcavadora



    private int etapaActual = 0; // Controla la etapa actual del flujo

    [Header("Objetos")]
    [SerializeField] private GameObject puntalesVigas; // Controlador del test
    [SerializeField] private GameObject estruturaVigas; // Controlador del test
    [SerializeField] private GameObject TablerosVigas; // Controlador del test
    [SerializeField] private GameObject PuntalesLosa; // Controlador del test
    [SerializeField] private GameObject andamio; // Controlador del test

    [Header("NPC-Dosificacion")]
    [SerializeField] private GameObject npcDosificacionvigas; // Controlador del test
    [SerializeField] private GameObject npcDosificacionlosa; // Controlador del test


    [SerializeField] private GameObject npcMangueraVigas; // NPC para el siguiente paso
    [SerializeField] private GameObject npcMangueraLosa; // NPC para el siguiente paso
    //
    [SerializeField] private InventarioVisual inventarioVisual; // Referencia al InventarioVisual
                                                                //


    [SerializeField] private FireBaseControllerMisiones fireBaseControllerMisiones; // Firebase

    //Agregado
    public int num8;
    public bool mision8Control;
    public bool losa;
    public int contClick = 0;
    
    public bool couroutineStarted8;
    public bool clic8, couroutineStarted8N;
    public int num8N;
    public bool mision8ControlN;
    public bool puedeGuardar;
    //
    void Awake()
    {
        fireBaseControllerMisiones = GameObject.Find("ControllerMisionesFirebase").GetComponent<FireBaseControllerMisiones>();
       
    }

    private void Update()
    {

        //Agregado No Finalizado
        if (!couroutineStarted8N && !mision8ControlN)
        {
            StartCoroutine(CorrutinaMision8N(1));
        }

        if (losa && contClick == 7)
        {
            Start();
            /*panelPrimeraMision.SetActive(false);
            imgPrimeraMision.SetActive(false);
            imgRecuerda.SetActive(false);
            panelAgradecimiento.SetActive(true);
            imagenMisionSuperior.SetActive(false);
            panelCorreo.SetActive(false);
            inventario.btnSiguiente.interactable = true;*/
        }
    }
    void Start()
    {
        mensajeUI.text = "Revisa las indicaciones para comenzar.";
        IniciarSimulacion();

        /*// Guardar en Firebase con estado "No finalizado"
        fireBaseControllerMisiones.OnSaveDataMisiones(1, "Mision_8", "Encofrado de vigas y losa", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), null, "No finalizado", () => { });
        UnityEngine.Debug.Log("Misión 8 iniciada y guardada en Firebase.");

        ///*/

        //GuardarProgresoFirebase();
    }

    public void IniciarSimulacion()
    {
        etapaActual++;
        mensajeUI.text = "Comienza colocando los puntales a las vigas";
        puntalesVigas.SetActive(true);
        puedeGuardar = true;
        if (!mision8ControlN)
        {
            clic8 = true;
        }
    }
    //
    public void FinalizarUso()
    {
        inventarioVisual.LimpiarInventario(); // Limpia el inventario al finalizar
    }
    //
    public void CompletarPuntalesVigas()
    {
        etapaActual++;
        mensajeUI.text = "Puntales de vigas completados. Ahora coloca la estructura de hierro a las vigas";
        //
        andamio.SetActive(true);
        estruturaVigas.SetActive(true);
        FinalizarUso();
        

    }

    public void CompletarEstructuraVigas()
    {
        etapaActual++;
        mensajeUI.text = "Estructura de hierro completada. Coloca el encofrado a las vigas";
        //
        andamio.SetActive(true);
        TablerosVigas.SetActive(true);
        FinalizarUso();
        

    }

    public void CompletarTablerosVigas()
    {
            etapaActual++;
            mensajeUI.text = "Encofrado de vigas completado. Prepara la mezcla para las vigas";
        //
        
        npcDosificacionvigas.SetActive(true);
            andamio.SetActive(true);
            FinalizarUso();
        
    }

    public void MezclaListas()
    {
        //mensajeUI.text = "¡La mezcla está lista! Recoge la mezcla presionando E";
        mensajeUI.text = "Recoge la manguera de la bomba de concreto";
        // Aquí puedes activar las zonas de aplicación de la mezcla
    }

    public void CompletarDosificacionVigas()
    {
            etapaActual++;
            mensajeUI.text = "Mezcla lista. Aplica la mezcla en las zonas marcadas";
            andamio.SetActive(true);
    }

    
    public void CompletarFundicionVigas()
    {

        etapaActual++;
        mensajeUI.text = "Fundición de vigas completada. Coloca los puntales para la losa";
        npcMangueraVigas.SetActive(false); // Activa el NPC para el siguiente paso
        npcDosificacionvigas.SetActive(false);
        PuntalesLosa.SetActive(true);
        
    }

    public void CompletarPuntalesLosa()
    {
        etapaActual++;
        mensajeUI.text = "Encofrado y estructura de losa completados. Prepara la mezcla para la fundición de la losa";
        
        npcDosificacionlosa.SetActive(true);
        FinalizarUso();
       
    }

    public void CompletarTablerosLosa()
    {
            etapaActual++;
            mensajeUI.text = "Tableros completados. Prepara la mezcla para fundir la losa";
    }

    public void CompletarDosificacionLosa()
    {

            etapaActual++;
            mensajeUI.text = "Mezcla lista. Aplica la mezcla en las zonas marcadas";
    }

    public void CompletarFundicionLosa()
    {
        etapaActual++;
        mensajeUI.text = "Bloque 3 completado. Prepárate para el test final.";
        npcMangueraLosa.SetActive(false); // Activa el NPC para el siguiente paso
        npcDosificacionlosa.SetActive(false);
        testController.SetBloque(3);
        NPCbloquesController.FinalizarSimulacion();

        //ActualizarProgresoFirebase();
        // Guardar en Firebase con estado "Finalizado"
        /*fireBaseControllerMisiones.UpdateDataMisiones(1, "Mision_8", "Encofrado de vigas y losa completado", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), "Finalizado", () => { });
        UnityEngine.Debug.Log("Misión 8 finalizada y guardada en Firebase.");*/
    }

    /*private void GuardarProgresoFirebase()
    {
        FireBaseControllerMisiones.GetResultadoMisiones(DataUsuarios.Instance.username, "Mision_8,", misiones =>
        {

            //int nuevoIntento = (misiones != null) ? misiones.Count + 1 : 1;

            //fireBaseControllerMisiones.OnSaveDataMisiones(nuevoIntento, "Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), null, estado, () => { });
            if (!misiones.ContainsKey("Mision_8"))
            {
                fireBaseControllerMisiones.OnSaveDataMisiones(1, "Mision_8", "Encofrado de vigas y losa", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", () => { });
                fireBaseControllerMisiones.CreateEmptyControlPointF2(gameObject);
            }
            else
            {
                FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_8", misionesRes =>
                {
                    if (misionesRes.ContainsKey($"intento{misionesRes.Last().Value.id.ToString("D4")}"))
                    {
                        fireBaseControllerMisiones.OnSaveDataMisiones(misionesRes.Last().Value.id + 1, "Mision_8", "Encofrado de vigas y losa", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", () => { });
                        fireBaseControllerMisiones.CreateEmptyControlPointF2(gameObject);
                    }
                });
            }
        });
    }*/
    /*private void ActualizarProgresoFirebase()
    {
        FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_8", misiones =>
        {
            //int nuevoIntento = (misiones != null) ? misiones.Count + 1 : 1;

            //fireBaseControllerMisiones.UpdateDataMisiones(nuevoIntento, "Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), null, estado, () => { });
            if (misiones.ContainsKey($"intento{misiones.Last().Value.id.ToString("D4")}"))
            {
                fireBaseControllerMisiones.UpdateDataMisiones(misiones.Last().Value.id, "Mision_8", "Encofrado de vigas y losa", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Finalizado", () => { });
                fireBaseControllerMisiones.ChangeStatusPlayerProgress();
            }
        });
    }*/

    //Agregado No finalizado
    IEnumerator CorrutinaMision8N(int sec)
    {

        if (clic8)
        {

            couroutineStarted8N = true;
            yield return new WaitForSeconds(sec);
            num8N++;
            couroutineStarted8N = false;

            if (num8N == 2)
            {

                FireBaseControllerMisiones.GetResultadoMisiones(DataUsuarios.Instance.username, "Mision_8,", misiones =>
                {

                    if (!misiones.ContainsKey("Mision_8"))
                    {
                        fireBaseControllerMisiones.OnSaveData(1, "Mision_8", "Encofrado de vigas y losa", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 0, "Excavaciones", 37, null, null, null, null, null,null, null, null, null, "0", "0", "0", "0");
                        //fireBaseControllerMisiones.OnSaveData(1, "Mision_8", "Encofrado de vigas y losa", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 0, "Excavaciones", 37, null, null, null, null, null,null, null, null, null, "0/0", "0/0", "0/0", "0/0");
                        fireBaseControllerMisiones.OnSaveDataMisiones(1, "Mision_8", "Encofrado de vigas y losa", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", () => { });
                        fireBaseControllerMisiones.CreateEmptyControlPointF2(gameObject);
                    }
                    else
                    {
                        FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_8", misionesRes =>
                        {
                            if (misionesRes.ContainsKey($"intento{misionesRes.Last().Value.id.ToString("D4")}"))
                            {
                                fireBaseControllerMisiones.OnSaveData(misionesRes.Last().Value.id + 1, "Mision_8", "Encofrado de vigas y losa", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 0, "Excavaciones", 37, null, null, null, null, null, null,null, null, null, "0", "0", "0", "0");
                                //fireBaseControllerMisiones.OnSaveData(misionesRes.Last().Value.id + 1, "Mision_8", "Encofrado de vigas y losa", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 0, "Excavaciones", 37, null, null, "37", "15", "15", "15", "38", "15", "15", "0", "0", "0", "0");
                                //fireBaseControllerMisiones.OnSaveData(misionesRes.Last().Value.id + 1, "Mision_8", "Encofrado de vigas y losa", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 0, "Excavaciones", 37, null, null, null, null, null, null, null, null, null, "0/0", "0/0", "0/0", "0/0");
                                fireBaseControllerMisiones.OnSaveDataMisiones(misionesRes.Last().Value.id + 1, "Mision_8", "Encofrado de vigas y losa", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", () => { });
                                fireBaseControllerMisiones.CreateEmptyControlPointF2(gameObject);
                            }
                        });
                    }

                });

            }
            yield break;
        }

    }

   


   

    /*private void OnDestroy()
    {
        if (etapaActual > 0 && etapaActual < 8)
        {
            //GuardarProgresoFirebase();
            //ActualizarProgresoFirebase();
            GuardarPuntoDeControl();

        }
    }*/

  
}
