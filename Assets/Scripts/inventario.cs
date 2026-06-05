using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Linq;
using FirebaseWebGL.Examples.Utils;
using FirebaseWebGL.Scripts.Objects;

public class inventario : MonoBehaviour
{
    public int cantidadArbolesCortados = 0;
    public int cantidaArbustosCortados = 0;
    public int cantidadEscombrosRecogidos = 0;
    public int cantidadEscombrosQuitados = 0;
    public int cantidadCaballetesColocados = 0;
    public int cantNivel = 0;
    public int cantEstacas = 0;
    public int cantTierra = 0;
    public int cantExcavaciones = 0;
    public int cantSostenimientos = 0;
    public bool couroutineStarted1;
    public int num1;
    public bool couroutineStarted2;
    public int num2;
    public bool couroutineStarted3;
    public int num3;
    public bool couroutineStarted4;
    public int num4;
    public bool couroutineStarted5;
    public int num5;
    private string medidasCorrectas = "0.00 - 0.00", medidasIngresadas;
    public Text textMedidas;
    public TextMeshProUGUI txtCantArobolesCortados;
    public TextMeshProUGUI txtCantArbustosCortados;
    public TextMeshProUGUI txtCantEscombrosRecogidos;
    public TextMeshProUGUI txtCantEscombrosQuitados;
    public TextMeshProUGUI txtCantCaballetesColocados;
    public TextMeshProUGUI txtCantNivel;
    public TextMeshProUGUI txtCantEstacas;
    public TextMeshProUGUI txtCantTierra;
    public TextMeshProUGUI txtCantExcavaciones;
    public TextMeshProUGUI txtCantSostenimientos;
    [SerializeField]
    private TextMeshProUGUI txtFase;
    [SerializeField]
    private GameObject panelHerramientas;
    public GameObject panelAyuda;
    [SerializeField]
    private GameObject panelrespuestas;
    [SerializeField]
    private interaccionNPC interaccion;
    [SerializeField]
    private TextMeshProUGUI respuestasText;
    [SerializeField]
    private GameObject texto;
    public GameObject panelDatos;
    [SerializeField]
    private GameObject tierraColocada;
    public GameObject btnAnterior;
    public Button btnSiguiente;
    [SerializeField]
    private Button btnRespuesta;
    [SerializeField]
    private GameObject faseIObj;

    public bool replanteo;
    public bool Caballetes_Colocados;
    public bool exavacionHecha;
    public bool nivelacion;
    public bool sostenimientos;
    public bool mision1Control, mision2Control, mision3Control, mision4Control, mision5Control;
    //Imagenes de los aciertos (Hits)
    public GameObject[] arbolesCortadosArr, arbustosCortadosArr, escombrosRecogidosArr, escombrosQuitadosArr, estacasColocadasArr, tierraColocadaArr, equiColocadaArr, caballetesColocadosArr, sostenimientosColocadosArr;
    public int number;
    [SerializeField]
    private FireBaseControllerMisiones fireBaseControllerMisiones;

    private Dictionary<string, UserDataMisiones> dictControl;
    public TextMeshProUGUI textoProgreso;
    private Indicaciones indicaciones;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]

    // Start is called before the first frame update
    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    void Awake()
    {
        indicaciones = GameObject.Find("Salir").GetComponent<Indicaciones>();
        ControlGuardadoJugadorPendiente();
    }

    void Start()
    {
        panelAyuda.SetActive(false);
        panelHerramientas.SetActive(false);
        panelDatos.SetActive(false);
        panelrespuestas.SetActive(false);
        tierraColocada.SetActive(false);

    }
    private void Update()
    {
        txtCantArobolesCortados.text = (cantidadArbolesCortados.ToString() + "/2");
        txtCantArbustosCortados.text = (cantidaArbustosCortados.ToString() + "/2");
        txtCantEscombrosRecogidos.text = (cantidadEscombrosRecogidos.ToString() + "/5");
        txtCantEscombrosQuitados.text = (cantidadEscombrosQuitados.ToString() + "/6");
        HitsPrimeraMision(cantidadArbolesCortados, cantidaArbustosCortados, cantidadEscombrosRecogidos, cantidadEscombrosQuitados);
        //
        txtCantEstacas.text = (cantEstacas.ToString() + "/2");
        txtCantTierra.text = (cantTierra.ToString() + "/1");
        txtCantNivel.text = (cantNivel.ToString() + "/2");
        HitsSegundaMision(cantEstacas, cantTierra, cantNivel);
        //
        txtCantCaballetesColocados.text = (cantidadCaballetesColocados.ToString() + "/8");
        HitsTerceraMision(cantidadCaballetesColocados);
        //
        txtCantExcavaciones.text = (cantExcavaciones.ToString() + "/1");

        //
        txtCantSostenimientos.text = (cantSostenimientos.ToString() + "/12");
        HitsQuintaMision(cantSostenimientos);
        misionesCompletas();
        textMedidas.text = "";

        if (nivelacion && !mision1Control)
        {
            if (!couroutineStarted1)
            {
                StartCoroutine(CorrutinaMision1(1));
            }
        }
        if (replanteo && !mision2Control)
        {
            if (!couroutineStarted2)
            {
                StartCoroutine(CorrutinaMision2(1));
            }
        }
        if (Caballetes_Colocados && !mision3Control)
        {
            if (!couroutineStarted3)
            {
                StartCoroutine(CorrutinaMision3(1));
            }
        }
        if (exavacionHecha && !mision4Control)
        {
            if (!couroutineStarted4)
            {
                StartCoroutine(CorrutinaMision4(1));
            }
        }
        if (sostenimientos && !mision5Control)
        {
            if (!couroutineStarted5)
            {
                StartCoroutine(CorrutinaMision5(1));
            }
        }

    }
    public void misionesCompletas()
    {

        if (!nivelacion)
        {
            if (cantidaArbustosCortados == 2 && cantidadArbolesCortados == 2 && cantidadEscombrosQuitados == 6 && cantidadEscombrosRecogidos == 5)
            {
                panelAyuda.SetActive(true);
                panelHerramientas.SetActive(false);
                txtFase.text = "";
                nivelacion = true;
                interaccion.nivelar = true;
                btnAnterior.SetActive(false);
            }
        }

        if (!replanteo)
        {
            if (cantEstacas == 2 && cantTierra == 1)
            {
                if (cantNivel == 2)
                {
                    //tierraColocada.SetActive(true);
                    btnSiguiente.interactable = false;
                    panelAyuda.SetActive(true);
                    panelHerramientas.SetActive(true);
                    txtFase.text = "";
                    texto.SetActive(true);
                    interaccion.primeraParte = true;
                    medidasIngresadas = textMedidas.text;
                    //body.text = "Debes ingresar los datos";
                    panelDatos.SetActive(true);
                    btnAnterior.SetActive(false);
                }
            }
        }
        if (!Caballetes_Colocados)
        {
            if (cantidadCaballetesColocados == 8)
            {
                panelAyuda.SetActive(true);
                panelHerramientas.SetActive(true);
                texto.SetActive(true);
                txtFase.text = "";
                Caballetes_Colocados = true;
                interaccion.mCaballetes = true;
                //interaccion.nivelar = true;
                btnAnterior.SetActive(false);
            }
        }

        if (!exavacionHecha)
        {
            if (cantExcavaciones == 1)
            {
                panelAyuda.SetActive(true);
                panelHerramientas.SetActive(true);
                texto.SetActive(true);
                txtFase.text = "";
                exavacionHecha = true;
                interaccion.mExcavar = true;
                interaccion.mSosenimiento = true;
                btnAnterior.SetActive(false);
            }
        }

        if (!sostenimientos)
        {
            if (cantSostenimientos == 12)
            {
                panelAyuda.SetActive(true);
                panelHerramientas.SetActive(true);
                texto.SetActive(true);
                txtFase.text = "";
                sostenimientos = true;
                interaccion.mSostenimientosReady = true;
                btnAnterior.SetActive(false);
            }
        }

    }
    public void validarMedidas()
    {

        medidasIngresadas = textMedidas.text;
        if (medidasIngresadas == medidasCorrectas)
        {
            btnSiguiente.interactable = true;
            panelrespuestas.SetActive(true);
            respuestasText.text = "Felicitaciones, ingresaste correctamente las medidas";
            btnRespuesta.interactable = false;
            replanteo = true;
        }
        else if (medidasIngresadas == null || medidasIngresadas != medidasCorrectas)
        {
            {
                panelrespuestas.SetActive(true);
                respuestasText.text = "Medidas incorrectas, por favor, vuelve a revisar";
            }
        }

    }

    public void HitsPrimeraMision(int numArboles, int numArbustos, int numEscombrosRemovidos, int numEscombrosEliminados)
    {
        if (numArboles != 0)
        {
            arbolesCortadosArr[numArboles - 1].SetActive(true);
        }
        if (numArbustos != 0)
        {
            arbustosCortadosArr[numArbustos - 1].SetActive(true);
        }
        if (numEscombrosRemovidos != 0)
        {
            escombrosRecogidosArr[numEscombrosRemovidos - 1].SetActive(true);
        }
        if (numEscombrosEliminados != 0)
        {
            escombrosQuitadosArr[numEscombrosEliminados - 1].SetActive(true);
        }
    }

    public void HitsSegundaMision(int numEstacas, int numTierra, int numEqui)
    {
        if (numEstacas != 0)
        {
            estacasColocadasArr[numEstacas - 1].SetActive(true);
        }
        if (numTierra != 0)
        {
            tierraColocadaArr[numTierra - 1].SetActive(true);
        }
        if (numEqui != 0)
        {
            equiColocadaArr[numEqui - 1].SetActive(true);
        }
    }

    public void HitsTerceraMision(int numCaballetes)
    {
        if (numCaballetes != 0)
        {
            caballetesColocadosArr[numCaballetes - 1].SetActive(true);
        }
    }

    public void HitsQuintaMision(int numSostenimientos)
    {
        if (numSostenimientos != 0)
        {
            sostenimientosColocadosArr[numSostenimientos - 1].SetActive(true);
        }
    }

    public void GrabarProgresoDB()
    {
        if (!nivelacion)
        {
            fireBaseControllerMisiones.OnPointControlSaveData(gameObject);
            fireBaseControllerMisiones.UpdateStatusData(gameObject);
        }
        else if (!replanteo)
        {
            fireBaseControllerMisiones.OnPointControlSaveData(gameObject);
            fireBaseControllerMisiones.UpdateStatusData(gameObject);
        }
        else if (!Caballetes_Colocados)
        {
            fireBaseControllerMisiones.OnPointControlSaveData(gameObject);
            fireBaseControllerMisiones.UpdateStatusData(gameObject);
        }
        else if (!exavacionHecha)
        {
            fireBaseControllerMisiones.OnPointControlSaveData(gameObject);
            fireBaseControllerMisiones.UpdateStatusData(gameObject);
        }
        else if (!sostenimientos)
        {
            fireBaseControllerMisiones.OnPointControlSaveData(gameObject);
            fireBaseControllerMisiones.UpdateStatusData(gameObject);
        }
    }
    
    public void DisplayInfo(string info)
    {
        Debug.Log(info);
    }
    
    public void DisplayErrorObject(string error)
    {
        var parsedError = StringSerializationAPI.Deserialize(typeof(FirebaseError), error) as FirebaseError;
        Debug.Log(parsedError.message);
    }

    IEnumerator CorrutinaMision1(int sec)
    {

        couroutineStarted1 = true;
        yield return new WaitForSeconds(sec);
        num1++;
        couroutineStarted1 = false;


        if (num1 == 2)
        {
            FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_1", misiones =>
            {
                if (misiones.ContainsKey($"intento{misiones.Last().Value.id.ToString("D4")}"))
                {
                    fireBaseControllerMisiones.UpdateDataMisiones(misiones.Last().Value.id, "Mision_1", "Limpiar el área", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Finalizado", () => { });
                    fireBaseControllerMisiones.ChangeStatusPlayerProgress();
                }
            });
        }
    }
    IEnumerator CorrutinaMision2(int sec)
    {

        couroutineStarted2 = true;
        yield return new WaitForSeconds(sec);
        num2++;
        couroutineStarted2 = false;

        if (num2 == 2)
        {
            FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_2", misiones =>
            {
                if (misiones.ContainsKey($"intento{misiones.Last().Value.id.ToString("D4")}"))
                {
                    fireBaseControllerMisiones.UpdateDataMisiones(misiones.Last().Value.id, "Mision_2", "Nivelación", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Finalizado", () => { });
                    fireBaseControllerMisiones.ChangeStatusPlayerProgress();
                }
            });
        }
    }
    IEnumerator CorrutinaMision3(int sec)
    {

        couroutineStarted3 = true;
        yield return new WaitForSeconds(sec);
        num3++;
        couroutineStarted3 = false;

        if (num3 == 2)
        {
            FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_3", misiones =>
            {
                if (misiones.ContainsKey($"intento{misiones.Last().Value.id.ToString("D4")}"))
                {
                    fireBaseControllerMisiones.UpdateDataMisiones(misiones.Last().Value.id, "Mision_3", "Replanteo", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Finalizado", () => { });
                    fireBaseControllerMisiones.ChangeStatusPlayerProgress();
                }
            });
        }
    }
    IEnumerator CorrutinaMision4(int sec)
    {

        couroutineStarted4 = true;
        yield return new WaitForSeconds(sec);
        num4++;
        couroutineStarted4 = false;

        if (num4 == 2)
        {
            FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_4", misiones =>
            {
                if (misiones.ContainsKey($"intento{misiones.Last().Value.id.ToString("D4")}"))
                {
                    fireBaseControllerMisiones.UpdateDataMisiones(misiones.Last().Value.id, "Mision_4", "Excavaciones", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Finalizado", () => { });
                    fireBaseControllerMisiones.ChangeStatusPlayerProgress();
                }
            });
        }
    }
    IEnumerator CorrutinaMision5(int sec)
    {

        couroutineStarted5 = true;
        yield return new WaitForSeconds(sec);
        num5++;
        couroutineStarted5 = false;

        if (num5 == 2)
        {
            FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_5", misiones =>
            {
                if (misiones.ContainsKey($"intento{misiones.Last().Value.id.ToString("D4")}"))
                {
                    fireBaseControllerMisiones.UpdateDataMisiones(misiones.Last().Value.id, "Mision_5", "Sostenimientos", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Finalizado", () => { });
                    fireBaseControllerMisiones.ChangeStatusPlayerProgress();
                }
            });
        }
    }

    private void ControlGuardadoJugadorPendiente()
    {
        fireBaseControllerMisiones.GetPointControllUser(controPoint =>
        {
            if (controPoint.ContainsKey("Fase1"))
            {
                if (controPoint.Count != 0)
                {
                    fireBaseControllerMisiones.cargoProgreso = true;
                    dictControl = controPoint;
                    interaccion.pararJuego(true, 0);
                    //textoProgreso.text = $"Tienes una sesión guardada en Fase 1 del {controPoint.Values.First().fechaControl}\n¿Qué deseas hacer?";
                    textoProgreso.text = $"Tienes una sesión guardada en Fase 1 del {controPoint["Fase1"].fechaControl}\n¿Qué deseas hacer?";
                    
                }
            }
            else
            {
                fireBaseControllerMisiones.cargoProgreso = false;
            }
        });
    }

    public void ReanudarProgresoBtn()
    {
        ReanudarProgresoJugador();
        fireBaseControllerMisiones.CreateEmptyControlPoint(gameObject);
        interaccion.pararJuego(false, 1);
        indicaciones.panelProgresoPendiente.SetActive(false);
    }

    public void EmpezarJuegoNuevamente()
    {
        fireBaseControllerMisiones.CreateEmptyControlPoint(gameObject);
        interaccion.pararJuego(false, 1);
        indicaciones.panelProgresoPendiente.SetActive(false);
    }

    private void ReanudarProgresoJugador()
    {
        switch (dictControl.Values.First().reto)
        {
            case "Mision_1":
                var nroIntentoGet = dictControl.Values.First().nroIntento;
                indicaciones.funcionSiguienteProgresoAceptar(dictControl.Values.First().reto);
                FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_1", intentoSalvado =>
                {
                    if (intentoSalvado.ContainsKey($"intento{intentoSalvado.Last().Value.id.ToString("D4")}"))
                    {
                        fireBaseControllerMisiones.OnSaveDataMisiones(intentoSalvado.Last().Value.id + 1, "Mision_1", "Limpiar el área", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", () => { });
                        
                    }
                });
                break;

            case "Mision_2":
                nivelacion = true;
                mision1Control = true;
                indicaciones.funcionSiguienteProgresoAceptar(dictControl.Values.First().reto);
                FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_2", intentoSalvado =>
                {
                    if (intentoSalvado.ContainsKey($"intento{intentoSalvado.Last().Value.id.ToString("D4")}"))
                    {
                        fireBaseControllerMisiones.OnSaveDataMisiones(intentoSalvado.Last().Value.id + 1, "Mision_2", "Nivelación", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", () => { });
                    }
                });
                break;

            case "Mision_3":
                nivelacion = true;
                mision1Control = true;
                replanteo = true;
                mision2Control = true;
                indicaciones.funcionSiguienteProgresoAceptar(dictControl.Values.First().reto);
                FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_3", intentoSalvado =>
                {
                    if (intentoSalvado.ContainsKey($"intento{intentoSalvado.Last().Value.id.ToString("D4")}"))
                    {
                        fireBaseControllerMisiones.OnSaveDataMisiones(intentoSalvado.Last().Value.id + 1, "Mision_3", "Replanteo", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", () => { });
               
                    }
                });
                break;

            case "Mision_4":
                nivelacion = true;
                mision1Control = true;
                replanteo = true;
                mision2Control = true;
                Caballetes_Colocados = true;
                mision3Control = true;
                indicaciones.funcionSiguienteProgresoAceptar(dictControl.Values.First().reto);
                FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_4", intentoSalvado =>
                {
                    if (intentoSalvado.ContainsKey($"intento{intentoSalvado.Last().Value.id.ToString("D4")}"))
                    {
                        fireBaseControllerMisiones.OnSaveDataMisiones(intentoSalvado.Last().Value.id + 1, "Mision_4", "Excavaciones", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", () => { });
          
                    }
                });
                break;

            case "Mison_5":
                nivelacion = true;
                mision1Control = true;
                replanteo = true;
                mision2Control = true;
                Caballetes_Colocados = true;
                mision3Control = true;
                exavacionHecha = true;
                mision4Control = true;
                indicaciones.funcionSiguienteProgresoAceptar(dictControl.Values.First().reto);
                FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_5", intentoSalvado =>
                {
                    if (intentoSalvado.ContainsKey($"intento{intentoSalvado.Last().Value.id.ToString("D4")}"))
                    {
                        fireBaseControllerMisiones.OnSaveDataMisiones(intentoSalvado.Last().Value.id + 1, "Mision_5", "Sostenimientos", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", () => { });
                    
                    }
                });
                break;
        }
    }

    private void OnDestroy()
    {
        if (interaccion.puedeGuardar)
        {
            GrabarProgresoDB();
        }
    }
}

