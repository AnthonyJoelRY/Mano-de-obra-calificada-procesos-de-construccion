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

public class Bloque2Flow : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI mensajeUI; // Mensaje para el usuario

    [Header("Controladores")]
    [SerializeField] private ColocarMaterialesControllerBloque2 colocarMaterialesController; // Controlador de materiales
    [SerializeField] private PrepararMezclaController prepararMezclaController; // Controlador de dosificación
    [SerializeField] private NPCBloqueController NPCbloquesController; // Objeto de la retroexcavadora
    [SerializeField] private TestBloque1Controller testController; // Controlador del test


    [Header("Objetos")]
    [SerializeField] private GameObject tablero;
    [SerializeField] private GameObject nPCtableros;

    [SerializeField] private GameObject npcMangueraColumnas; // NPC para el siguiente paso
   

    //
    [SerializeField] private InventarioVisual inventarioVisual; // Referencia al InventarioVisual
                                                                //

    [SerializeField] private FireBaseControllerMisiones fireBaseControllerMisiones; // Firebase

    private int etapaActual = 0; // Controla la etapa actual del flujo

    //Agregado
    public int num7;
    public bool mision7Control;
    public bool columnas;
    public int contClick = 0;
    public bool couroutineStarted7;
    public bool clic7, couroutineStarted7N;
    public int num7N;
    public bool mision7ControlN;
    public bool puedeGuardar;
    //


    void Awake()
    {
        fireBaseControllerMisiones = GameObject.Find("ControllerMisionesFirebase").GetComponent<FireBaseControllerMisiones>();
        
    }

    private void Update()
    {

        //Agregado No Finalizado
        if (!couroutineStarted7N && !mision7ControlN)
        {
            StartCoroutine(CorrutinaMision7N(1));
        }


        if (columnas && contClick == 5)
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

    public void Start()
    {
        mensajeUI.text = "Revisa las indicaciones para comenzar";
        
        tablero.SetActive(false);
        nPCtableros.SetActive(false);
        IniciarSimulacion();
        /*
        // Consultar el número de intentos actuales en Firebase
        FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_6", misiones =>
        {
            int nuevoIntento = (misiones != null) ? misiones.Count + 1 : 1;
            // Guardar en Firebase con estado "No finalizado"
            fireBaseControllerMisiones.OnSaveDataMisiones(nuevoIntento, "Mision_7", "Encofrado de columnas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), null, "No finalizado", () => { });
        UnityEngine.Debug.Log("Misión 7 iniciada y guardada en Firebase.");

        ///
        });*/

        // Guardar inicio de la misión en Firebase
       // GuardarProgresoFirebase();
    }

    public void IniciarSimulacion()
    {
        etapaActual++;
        mensajeUI.text = "Recoge el tablero y coloca en las zonas asignadas";
        tablero.gameObject.SetActive(true);
        colocarMaterialesController.enabled = true;
        //colocarMaterialesController.RecogerTablero();
        
        puedeGuardar = true;
        if (!mision7ControlN)
        {
            clic7 = true;
        }
    }

    //
    public void FinalizarUso()
    {
        inventarioVisual.LimpiarInventario(); // Limpia el inventario al finalizar
    }
    //

    public void CompletarTableros()
    {
        if (etapaActual == 1)
        {
            etapaActual++;
            mensajeUI.text = "Todos los tableros colocados. Prepara y agrega el hormigón";
           
            //colocarMaterialesController.RecogerPuntal();
            //actvar el NPC de dosificiacion
            nPCtableros.SetActive(true);
            FinalizarUso();
            
        }
    }

    public void CompletarPuntales()
    {
        if (etapaActual == 2)
        {
            etapaActual++;
            mensajeUI.text = "Todos los puntales colocados. Prepara la mezcla para fundir las columnas.";
            npcMangueraColumnas.SetActive(false); // Activa el NPC para el siguiente paso
            FinalizarUso();
            
            //prepararMezclaController.enabled = true;
            //prepararMezclaController.IniciarPregunta();
        }
    }
    public void MezclaLista()
    {
        //mensajeUI.text = "¡La mezcla está lista! Recoge la mezcla presionando E";
        mensajeUI.text = "Recoge la manguera de la bomba de concreto";
        // Aquí puedes activar las zonas de aplicación de la mezcla
    }
    public void CompletarDosificacion()
    {
        etapaActual++;
        nPCtableros.gameObject.SetActive(false); 
        mensajeUI.text = "¡Bloque 2 completado! Prepárate para el test.";
        npcMangueraColumnas.SetActive(false); // Activa el NPC para el siguiente paso
        NPCbloquesController.FinalizarSimulacion();
        testController.SetBloque(2);
        NPCbloquesController.FinalizarSimulacion();

        //ActualizarProgresoFirebase();
        // Consultar el número de intentos actuales y guardar como "Finalizado"
        /* FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_6", misiones =>
         {
             int nuevoIntento = (misiones != null) ? misiones.Count + 1 : 1;
             // Guardar en Firebase con estado "Finalizado"
             fireBaseControllerMisiones.UpdateDataMisiones(nuevoIntento, "Mision_7", "Encofrado de columnas completado", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), "Finalizado", () => { });
         UnityEngine.Debug.Log("Misión 7 finalizada y guardada en Firebase.");
         });*/
    }


    /*private void GuardarProgresoFirebase()
    {
        FireBaseControllerMisiones.GetResultadoMisiones(DataUsuarios.Instance.username, "Mision_7,", misiones =>
        {

            //int nuevoIntento = (misiones != null) ? misiones.Count + 1 : 1;

            //fireBaseControllerMisiones.OnSaveDataMisiones(nuevoIntento, "Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), null, estado, () => { });
            if (!misiones.ContainsKey("Mision_7"))
            {
                fireBaseControllerMisiones.OnSaveDataMisiones(1, "Mision_7", "Encofrado de columnas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", () => { });
                fireBaseControllerMisiones.CreateEmptyControlPointF2(gameObject);
            }
            else
            {
                FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_7", misionesRes =>
                {
                    if (misionesRes.ContainsKey($"intento{misionesRes.Last().Value.id.ToString("D4")}"))
                    {
                        fireBaseControllerMisiones.OnSaveDataMisiones(misionesRes.Last().Value.id + 1, "Mision_7", "Encofrado de columnas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", () => { });
                        fireBaseControllerMisiones.CreateEmptyControlPointF2(gameObject);
                    }
                });
            }
        });
    }*/
    /*private void ActualizarProgresoFirebase()
    {
        FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_7", misiones =>
        {
            //int nuevoIntento = (misiones != null) ? misiones.Count + 1 : 1;

            //fireBaseControllerMisiones.UpdateDataMisiones(nuevoIntento, "Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), null, estado, () => { });
            if (misiones.ContainsKey($"intento{misiones.Last().Value.id.ToString("D4")}"))
            {
                fireBaseControllerMisiones.UpdateDataMisiones(misiones.Last().Value.id, "Mision_7", "Encofrado de columnas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Finalizado", () => { });
                fireBaseControllerMisiones.ChangeStatusPlayerProgress();
            }
        });
    }*/

    //Agregado No finalizado
    IEnumerator CorrutinaMision7N(int sec)
    {

        if (clic7)
        {
            
            couroutineStarted7N = true;
            yield return new WaitForSeconds(sec);
            num7N++;
            couroutineStarted7N = false;
            
            if (num7N == 2)
            {
                
                FireBaseControllerMisiones.GetResultadoMisiones(DataUsuarios.Instance.username, "Mision_7,", misiones =>
                {

                    if (!misiones.ContainsKey("Mision_7"))
                    {
                        fireBaseControllerMisiones.OnSaveData(1, "Mision_7", "Encofrado de columnas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 0, "Excavaciones", 37, null, null, null, null, null, null, null, "0", "0", null, null, null, null);
                        //fireBaseControllerMisiones.OnSaveData(1, "Mision_7", "Encofrado de columnas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 0, "Excavaciones", 37, null, null, null, null, null, null, null, "0/0", "0/0", null, null, null, null);
                        fireBaseControllerMisiones.OnSaveDataMisiones(1, "Mision_7", "Encofrado de columnas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", () => { });
                        fireBaseControllerMisiones.CreateEmptyControlPointF2(gameObject);
                    }
                    else
                    {
                        FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_7", misionesRes =>
                        {
                            if (misionesRes.ContainsKey($"intento{misionesRes.Last().Value.id.ToString("D4")}"))
                            {
                                fireBaseControllerMisiones.OnSaveData(misionesRes.Last().Value.id + 1, "Mision_7", "Encofrado de columnas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 0, "Excavaciones", 37, null, null, null, null, null, null, null, "0", "0", null, null, null, null);
                                //fireBaseControllerMisiones.OnSaveData(misionesRes.Last().Value.id + 1, "Mision_7", "Encofrado de columnas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 0, "Excavaciones", 37, null, null, "37", "15", "15", "15", "38", "0", "0", null, null, null, null);
                                //fireBaseControllerMisiones.OnSaveData(misionesRes.Last().Value.id + 1, "Mision_7", "Encofrado de columnas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 0, "Excavaciones", 37, null, null, null, null, null, null, null, "0/0", "0/0", null, null, null, null);
                                fireBaseControllerMisiones.OnSaveDataMisiones(misionesRes.Last().Value.id + 1, "Mision_7", "Encofrado de columnas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", () => { });
                                fireBaseControllerMisiones.CreateEmptyControlPointF2(gameObject);
                            }
                        });
                    }

                });

            }
            yield break;
        }

    }

    


}
