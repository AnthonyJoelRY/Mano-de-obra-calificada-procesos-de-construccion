using UnityEngine;
using TMPro;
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


public class Bloque1Flow : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI mensajeUI; // Mensaje para el usuario
    [SerializeField] private GameObject panelTest; // Mensaje para el usuario
    public UnityEngine.UI.Image fondoImagen;
    [SerializeField] private GameObject interfazTemporal; // Objeto de la interfaz
    [SerializeField] private float duracionInterfaz = 3f; // Duración en segundos
    [SerializeField] private GameObject panelRetroBajar; 
    [SerializeField] private TextMeshProUGUI mensajeUIE; 


    [Header("Scripts")]
    [SerializeField] private Fase4RetroexcavadoraManager retoScriptM; // Objeto de la retroexcavadora
    [SerializeField] private PicoController picoController; // Objeto de la retroexcavadora
    [SerializeField] private NPCBloqueController NPCbloquesController; // Objeto de la retroexcavadora
    //[SerializeField] private PrepararMezclaController prepararMezclaController; // Script de dosificación
    [SerializeField] private TestBloque1Controller testController; // Controlador del test
    [SerializeField] private InventarioVisual inventarioVisual; // Referencia al InventarioVisual
    [SerializeField] private StopGame stopgame; // Referencia al InventarioVisual
    [SerializeField] private AplicarMezclaController aplicarMS2; // Referencia al InventarioVisual


    [Header("Objetos")]
    [SerializeField] private GameObject retroexcavadora; // Objeto de la retroexcavadora
    [SerializeField] private GameObject[] puntosExcavacion; // Puntos de excavación
    [SerializeField] private GameObject[] puntosExcavacionPico; // Puntos de excavación
    [SerializeField] private GameObject npcPico; // NPC para el siguiente paso
    [SerializeField] private GameObject npcPico1; // NPC para el siguiente paso
    [SerializeField] private GameObject npcCarretillaReplantillo; // NPC para el siguiente paso
    [SerializeField] private GameObject npcCarretillaZapatas; // NPC para el siguiente paso
    [SerializeField] private GameObject npcCarretillaCimentacion; // NPC para el siguiente paso
    [SerializeField] private GameObject pisoofalsoo; // NPC para el siguiente paso
    [SerializeField] private GameObject pisoofalsooZanja; // NPC para el siguiente paso
    [SerializeField] private GameObject npcMezcla; // NPC para la dosificación
    [SerializeField] private GameObject cadenazapata; // NPC para la dosificación
    [SerializeField] private GameObject encofrado; // NPC para la dosificación
    [SerializeField] private GameObject npcMezclaZapatas; // NPC para la dosificación
    [SerializeField] private GameObject npcMezclaContrapiso; // NPC para la dosificación
    [SerializeField] private GameObject tierra; // NPC para la dosificación

    [SerializeField] private FireBaseControllerMisiones fireBaseControllerMisiones; // Firebase
   
    private int etapaActual = 0; // Controla la etapa actual del flujo
    private int excavacionesCompletadas = 0; // Controla el progreso de las excavaciones
    
    private int excavacionesCompletadasPico = 0; // Controla el progreso de las excavaciones
    private bool puedeBajarseRetro = false;

    //Agregado
    public int num6;
    public bool mision6Control;
    public bool excavacion;
    public int contClick = 0;
    public bool couroutineStarted6;
    public bool clic6, couroutineStarted6N;
    public int num6N;
    public bool mision6ControlN;

    [SerializeField] private Bloque2Flow bloque2Flow; // Referencia al flujo del bloque
    [SerializeField] private Bloque3Flow bloque3Flow; // Referencia al flujo del bloque
    //
    private bool puedeHablarConNPC = false; // Controla si el jugador puede interactuar con el NPC

    private Dictionary<string, UserDataMisiones> dictControl;
    public TextMeshProUGUI textoProgreso;
   
    private NPCBloqueController npcbloqueController;

    private AplicarMezclaContrapisoController aplicarMezclaContrapisoController;
    public bool puedeGuardar;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]



    void Awake()
    {
        npcbloqueController = GameObject.Find("Mision1").GetComponent<NPCBloqueController>();
        aplicarMezclaContrapisoController = GameObject.Find("bloque1").GetComponent<AplicarMezclaContrapisoController>();
        //npcBloqueController = GameObject.Find("NPC").GetComponent<NPCBloqueController>();
        fireBaseControllerMisiones = GameObject.Find("ControllerMisionesFirebase").GetComponent<FireBaseControllerMisiones>();
        //ControlGuardadoJugadorPendiente();
    }


    void Start()
    {

       

        fondoImagen.gameObject.SetActive(true);
        mensajeUI.gameObject.SetActive(true);
        npcPico.SetActive(false);
        npcMezcla.SetActive(false);
        npcMezclaZapatas.SetActive(false);
        npcMezclaContrapiso.SetActive(false);
        cadenazapata.gameObject.SetActive(false);
        encofrado.gameObject.SetActive(false);
        

        // Iniciar con las tarjetas activas
        FinalizarTarjetas();

       
        // Guardar inicio de la misión en Firebase
        //GuardarProgresoFirebase();
        



    }

    private void Update()
    {
        
        //Agregado No Finalizado
        if (!couroutineStarted6N && !mision6ControlN)
        {
            StartCoroutine(CorrutinaMision6N(1));
        }

        ////////
        ///
        

        //CompletarFundicionContrapiso();
        //Agredado Finalizado
        /*if (aplicarMezclaContrapisoController.excavacion && !mision6Control)
        */


    }
    public static bool picoActive = false;

    
    public void FinalizarTarjetas()
    {
        // Avanzar a la etapa de dirigirse a la retroexcavadora
        etapaActual++;
        mensajeUI.text = "Dirígete a la retroexcavadora";
        retroexcavadora.SetActive(true);
        retoScriptM.enabled = true;
        SubirRetroexcavadora();
        
        //GuardarProgresoDB();
    }

    public void SubirRetroexcavadora()
    {
       
        if (etapaActual == 1)
        {
            etapaActual++;
            mensajeUI.text = "Dirígete a la retroexcavadora";
            pisoofalsoo.SetActive(false);
            ActivarPuntosExcavacion();

            
            puedeGuardar = true;
            if (!mision6ControlN)
            {
                clic6 = true;
            }
            
        }

        
        
        
       
    }

    private void ActivarPuntosExcavacion()
    {
        foreach (GameObject punto in puntosExcavacion)
        {
            punto.SetActive(true); // Activa los puntos de excavación
        }
    }


    public void FinalizarUso()
    {
        inventarioVisual.LimpiarInventario(); // Limpia el inventario al finalizar
    }


    public void CompletarExcavacion()
    {
        
            excavacionesCompletadas++;
        
            if (excavacionesCompletadas == puntosExcavacion.Length)
            {
                // Todas las excavaciones completadas
                etapaActual++;
                //mensajeUI.text = "Realiza la excavación de las zanjas. Utiliza pico, se encuentra en la bodega";
                //ocultarse la tierra
                tierra.SetActive(false);
               
                BajarRetroexcavadora();
            }
        
    }

    public void BajarRetroexcavadora()
    {
        if (etapaActual == 3)
        {
            etapaActual++;
            mensajeUI.text = "Dirígete hacia la bodega, recoge el pico y excava en los puntos";
            npcPico.SetActive(true);
            picoController.enabled = true;
            picoActive = true;
            panelRetroBajar.SetActive(true);
            mensajeUIE.text = "'H' para bajar del vehículo";
            StartCoroutine(VerificarBajada());
            
        }
    }
    public void CompletarExcavacion2()
    {

        excavacionesCompletadas++;

        if (excavacionesCompletadas == puntosExcavacion.Length)
        {
            // Todas las excavaciones completadas
            etapaActual++;
            //mensajeUI.text = "Realiza la excavación de las zanjas. Utiliza pico, se encuentra en la bodega";
            //ocultarse la tierra
            tierra.SetActive(false);

            BajarRetroexcavadora2();
        }

    }

    public void BajarRetroexcavadora2()
    {
        if (etapaActual == 3)
        {
            etapaActual++;
            mensajeUI.text = "Dirígete hacia la bodega, recoge el pico y excava en los puntos";
            npcPico.SetActive(true);
            picoController.enabled = true;
            picoActive = true;
            panelRetroBajar.SetActive(false);
            mensajeUIE.text = "";
            StartCoroutine(VerificarBajada());

        }
    }
    private IEnumerator VerificarBajada()
    {
        while (true)
        {
            if (Input.GetKeyDown(KeyCode.H))
            {
                panelRetroBajar.SetActive(false);
                mensajeUIE.text = "";
                retroexcavadora.SetActive(false);
                MostrarInterfazTemporal();

                break;
            }
            yield return null;
        }
    }
    private void MostrarInterfazTemporal()
    {
        stopgame.pararJuego(true, 0);
        if (interfazTemporal != null)
        {
            interfazTemporal.SetActive(true); // Activa la interfaz
        }
        else
        {
            UnityEngine.Debug.LogWarning("No se ha asignado ninguna interfaz temporal en el inspector.");
        }
    }
    public void ContinuarInterfazTemporal() 
    {
        interfazTemporal.SetActive(false); // Desactiva la interfaz
        stopgame.pararJuego(false, 1);
    }
    public void CompletarExcavacionPico()
    {
        excavacionesCompletadasPico++;

        if (excavacionesCompletadasPico == puntosExcavacionPico.Length)
        {
            // Todas las excavaciones completadas
            etapaActual++;
            npcPico.SetActive(false); // Activa el NPC para el siguiente paso
            npcPico1.SetActive(false); // Activa el NPC para el siguiente paso
            
            mensajeUI.text = "Prepara el replantillo. Dirígete al operador de mezcla";
            FinalizarUso();
            npcMezcla.SetActive(true); // Activa el NPC para la mezcla
            UnityEngine.Debug.Log("que ahi aqui"+etapaActual);
           

        }
    }

    //public void DosificacionReplantillo()
    //{
    //    if (etapaActual == 4)
    //    {
    //        etapaActual++;
    //        mensajeUI.text = "Selecciona la dosificación correcta para el replantillo.";

    //    }
    //}
    public void MezclaLista1()
    {
        mensajeUI.text = "Recoge la carretilla";
        // Aquí puedes activar las zonas de aplicación de la mezcla
    }
    public void CompletarReplantillo()
    {
        mensajeUI.text = "Coloca la estructura de zapatas y zanjas. Dirígete a la armadura de hierro";
        npcCarretillaReplantillo.SetActive(false); // Activa el NPC para el siguiente paso
        cadenazapata.gameObject.SetActive(true);
        npcMezcla.gameObject.SetActive(false);

       
    }
    
    public void CompletarEstruturas()
    {
        mensajeUI.text = "Coloca los tableros de zapatas y zanjas. Dirígete al encofrado de madera";
        ///
        FinalizarUso();
        ///
        encofrado.gameObject.SetActive(true);
        

    }

    public void CompletarEnconfrado()
    {
            etapaActual++;     
            mensajeUI.text = "Prepara la mezcla para la fundición de zapatas y cadenas. Dirígete al operador de mezcla";
            ///
            FinalizarUso();
            ///
            npcMezclaZapatas.SetActive(true); // Activa el NPC para la mezcla
          

    }
    
    public void CompletarFuncionZapatas()
    {
            etapaActual++;
        
        mensajeUI.text = "Prepara la mezcla para el contrapiso. Dirígete al operador de mezcla";
            npcCarretillaZapatas.SetActive(false); // Activa el NPC para el siguiente paso
            npcMezclaZapatas.SetActive(false); // Activa el NPC para la mezcla
            npcMezclaContrapiso.SetActive(true); // Activa el NPC para la mezcla
            

    }
    
    public void CompletarFundicionContrapiso()
    {
        
            etapaActual++;
       
            mensajeUI.text = "MISIÓN CUMPLIDA";
            npcCarretillaCimentacion.SetActive(false); // Activa el NPC para el siguiente paso
            npcMezclaContrapiso.SetActive(false);
            pisoofalsoo.SetActive(true);
            aplicarMS2.enabled=false;
            
            UnityEngine.Debug.Log("Etapa actual es:" + etapaActual);

     
        if (etapaActual==8)
            {
            //panelTest.gameObject.SetActive(true);

            testController.SetBloque(1);
            //excavacion = true;
            NPCbloquesController.FinalizarSimulacion();
            //if (!excavacion)
            //{
            // Guardar misión como "Finalizado" en Firebase
            //ActualizarProgresoFirebase();
            //}
            //excavacion = true;
        }

        


    }

    


    /*private void GuardarProgresoFirebase()
    {
        FireBaseControllerMisiones.GetResultadoMisiones(DataUsuarios.Instance.username, "Mision_6,", misiones =>
        {

            
            if (!misiones.ContainsKey("Mision_6"))
            {
                fireBaseControllerMisiones.OnSaveDataMisiones(1, "Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", () => { });
                fireBaseControllerMisiones.CreateEmptyControlPointF2(gameObject);
            }
            else
            {
                FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_6", misionesRes =>
                {
                    if (misionesRes.ContainsKey($"intento{misionesRes.Last().Value.id.ToString("D4")}"))
                    {
                        fireBaseControllerMisiones.OnSaveDataMisiones(misionesRes.Last().Value.id + 1, "Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", () => { });
                        fireBaseControllerMisiones.CreateEmptyControlPointF2(gameObject);
                    }
                });
            }
        });
    }*/
    /*private void ActualizarProgresoFirebase()
    {
        FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_6", misiones =>
        {
            //int nuevoIntento = (misiones != null) ? misiones.Count + 1 : 1;

            //fireBaseControllerMisiones.UpdateDataMisiones(nuevoIntento, "Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), null, estado, () => { });
            if (misiones.ContainsKey($"intento{misiones.Last().Value.id.ToString("D4")}"))
            {
                fireBaseControllerMisiones.UpdateDataMisiones(misiones.Last().Value.id, "Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Finalizado", () => { });
                fireBaseControllerMisiones.ChangeStatusPlayerProgress();
            }
        });
    }*/

   


    //Agregado No finalizado
    IEnumerator CorrutinaMision6N(int sec)
    {

        if (clic6)
        {
            UnityEngine.Debug.Log(num6N);
            couroutineStarted6N = true;
            yield return new WaitForSeconds(sec);
            num6N++;
            couroutineStarted6N = false;
            UnityEngine.Debug.Log(num6N);
            if (num6N == 2)
            {
                UnityEngine.Debug.Log(num6N);
                FireBaseControllerMisiones.GetResultadoMisiones(DataUsuarios.Instance.username, "Mision_6,", misiones =>
                {

                    if (!misiones.ContainsKey("Mision_6"))
                    {
                        fireBaseControllerMisiones.OnSaveData(1, "Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 0, "Excavaciones", 37, null, null, "0", "0", "0", "0", "0",null,null,null,null,null,null);
                        //fireBaseControllerMisiones.OnSaveData(1, "Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 0, "Excavaciones", 37, null, null, "0/0", "0/0", "0/0", "0/0", "0/0", null, null, null, null, null, null);
                        fireBaseControllerMisiones.OnSaveDataMisiones(1, "Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", () => { });
                        
                        fireBaseControllerMisiones.CreateEmptyControlPointF2(gameObject);
                    }
                    else
                    {
                        FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_6", misionesRes =>
                        {
                            if (misionesRes.ContainsKey($"intento{misionesRes.Last().Value.id.ToString("D4")}"))
                            {
                                fireBaseControllerMisiones.OnSaveData(misionesRes.Last().Value.id + 1, "Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 0, "Excavaciones", 37, null, null, "0", "0", "0", "0", "0", null, null, null, null, null, null);
                                //fireBaseControllerMisiones.OnSaveData(misionesRes.Last().Value.id + 1, "Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 0, "Excavaciones", 37, null, null, "0/0", "0/0", "0/0", "0/0", "0/0", null, null, null, null, null, null);
                                fireBaseControllerMisiones.OnSaveDataMisiones(misionesRes.Last().Value.id + 1, "Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", () => { });
                                fireBaseControllerMisiones.CreateEmptyControlPointF2(gameObject);
                            }
                        });
                    }

                });

            }
            yield break;
        }

    }
    


    private void ControlGuardadoJugadorPendiente()
    {
        fireBaseControllerMisiones.GetPointControllUser(controPoint2 =>
        {
            if (controPoint2.ContainsKey("Fase2"))
            {
                if (controPoint2.Count != 0)
                {
                    fireBaseControllerMisiones.cargoProgresoF2 = true;
                    dictControl = controPoint2;
                    NPCbloquesController.pararJuego(true, 0);
                    //textoProgreso.text = $"Tienes una sesión guardada en Fase 2 del {controPoint2.Values.First().fechaControl}\n¿Qué deseas hacer?";
                    textoProgreso.text = $"Tienes una sesión guardada en Fase 2 del {controPoint2["Fase2"].fechaControl}\n¿Qué deseas hacer?";
                }
            }
            else
            {
                fireBaseControllerMisiones.cargoProgresoF2 = false;
            }
        });
    }

    public void ReanudarProgresoBtn()
    {
        UnityEngine.Debug.LogWarning("ngresa al metodo reanudar");
        ReanudarProgresoJugador();
        fireBaseControllerMisiones.CreateEmptyControlPointF2(gameObject);
        NPCbloquesController.pararJuego(false, 1);
        NPCbloquesController.panelProgresoPendiente.SetActive(false);
        
    }

    
    public void EmpezarJuegoNuevamente()
    {
        fireBaseControllerMisiones.CreateEmptyControlPointF2(gameObject);
        NPCbloquesController.pararJuego(false, 1);
        NPCbloquesController.panelProgresoPendiente.SetActive(false);
            
       
    }

    private void ReanudarProgresoJugador()
    {
        UnityEngine.Debug.LogWarning("Dentro del metodo reanudar");
        switch (dictControl.Values.First().reto)
        {
            case "Mision_6":
                UnityEngine.Debug.LogWarning("Ingresa a mision 6");
                var nroIntentoGet = dictControl.Values.First().nroIntento;
                UnityEngine.Debug.LogWarning("Ingresa a funcion de mision 6");
                funcionSiguienteProgresoAceptar(dictControl.Values.First().reto);
                FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_6", intentoSalvado =>
                {
                    if (intentoSalvado.ContainsKey($"intento{intentoSalvado.Last().Value.id.ToString("D4")}"))
                    {
                        fireBaseControllerMisiones.OnSaveDataMisiones(intentoSalvado.Last().Value.id + 1, "Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", () => { });

                    }
                });
                break;

            case "Mision_7":
                UnityEngine.Debug.LogWarning("Ingresa a mision 7");
                excavacion = true;
                //aplicarMezclaContrapisoController.StartCoroutine(aplicarMezclaContrapisoController.CorrutinaMision6());
                mision6Control = true;
                UnityEngine.Debug.LogWarning("Ingresa a funcion de mision 7");
                funcionSiguienteProgresoAceptar(dictControl.Values.First().reto);
                FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_7", intentoSalvado =>
                {
                    if (intentoSalvado.ContainsKey($"intento{intentoSalvado.Last().Value.id.ToString("D4")}"))
                    {
                        fireBaseControllerMisiones.OnSaveDataMisiones(intentoSalvado.Last().Value.id + 1, "Mision_7", "Encofrado de columnas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", () => { });
                    }
                });
                break;

            case "Mision_8":
                excavacion= true;
                mision6Control = true;
                bloque2Flow.columnas = true;
                bloque2Flow.mision7Control = true;
                funcionSiguienteProgresoAceptar(dictControl.Values.First().reto);
                FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_8", intentoSalvado =>
                {
                    if (intentoSalvado.ContainsKey($"intento{intentoSalvado.Last().Value.id.ToString("D4")}"))
                    {
                        fireBaseControllerMisiones.OnSaveDataMisiones(intentoSalvado.Last().Value.id + 1, "Mision_8", "Encofrado de vigas y losa", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", () => { });

                    }
                });
                break;

            
        }
    }

    /*private void ReanudarProgresoJugador()
    {
        var control = dictControlF2.Values.First().reto;
        if (control == "Mision_6")
        {

            var nroIntentoGet = dictControlF2.Values.First().nroIntento;
            funcionSiguienteProgresoAceptar(dictControlF2.Values.First().reto);
            FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_6", intentoSalvado =>
            {
                if (intentoSalvado.ContainsKey($"intento{intentoSalvado.Last().Value.id.ToString("D4")}"))
                {
                    fireBaseControllerMisiones.OnSaveDataMisiones(intentoSalvado.Last().Value.id + 1, "Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", () => { });

                }
            });




        }
    }*/


    /*public void funcionSiguienteProgresoAceptar(string reto)
    {
        puedeHablarConNPC = true;

        if (reto == "Mision_6")
        {

            mision6ControlN = true;


        }
    }*/

    public void funcionSiguienteProgresoAceptar(string reto)
    {
        puedeHablarConNPC = true;
        //player.enabled = true;

        switch (reto)
        {
            case "Mision_6":
                mision6Control = true;
                UnityEngine.Debug.LogWarning("dentro de la funcion de mision 6");
                break;
            case "Mision_7":
                UnityEngine.Debug.LogWarning("dentro de la funcion de mision 7");
                //_inventario.couroutineStarted6 = true;
                ///
                //interaccionNPC.nivelar = true;
                bloque2Flow.mision7Control = true;
                npcbloqueController.excavacion = true;
                npcbloqueController.contClick = 3;
                //interaccionNPC.contClick = 3;
                break;
            case "Mision_8":
                // _inventario.couroutineStarted7 = true;
                ///
                //interaccionNPC.primeraParte = true;
                bloque3Flow.mision8Control = true;
                bloque2Flow.columnas = true;
                bloque2Flow.contClick = 5;
                //
                
                //bloque3Flow.losa = true;
                //bloque3Flow.contClick = 5;
                //interaccionNPC.contClick = 5;
                break;
            
        }
    }

}






