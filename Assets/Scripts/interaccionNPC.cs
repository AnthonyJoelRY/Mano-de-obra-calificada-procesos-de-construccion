using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;
using TMPro;
using UnityEngine.UI;
using System.Linq;
using FirebaseWebGL.Examples.Utils;
using FirebaseWebGL.Scripts.Objects;

public class interaccionNPC : MonoBehaviour
{
    public GameObject panel;
    public bool entro, interactuar;
    public FirstPersonController fpsScirpt;
    public int contClick = 0;
    public TextMeshProUGUI txtobjetevo;
    public GameObject waypoint;
    public GameObject ripple;
    public bool clic1, clic2, clic3, clic4, clic5, couroutineStarted1, couroutineStarted2, couroutineStarted3, couroutineStarted4, couroutineStarted5;
    public int num1, num2, num3, num4, num5;
    public bool primeraParte;
    public bool nivelar;
    public bool mExcavar;
    public bool mCaballetes, mSosenimiento;
    public bool entramosCaballete;
    public bool mision1Control, mision2Control, mision3Control, mision4Control, mision5Control;
    public bool sostenimientosReady, mSostenimientosReady;
    public GameObject panelPrimeraMision;
    public GameObject panelSegundaMision;
    public GameObject panelTerceraMision;
    public GameObject panelCuartaMision;
    public GameObject panelQuintaMision;
    [SerializeField]
    private GameObject personajeAyuda;
    [SerializeField]
    private GameObject caballetes;
    [SerializeField]
    private GameObject panelHerramientas;
    [SerializeField]
    private GameObject panelRespuestas;
    [SerializeField]
    private AgarrarObjeto agarrarObj;
    public bool mNivelar;
    [SerializeField]
    private GameObject fase1;
    [SerializeField]
    private GameObject panelPresione;
    [SerializeField]
    private GameObject volqueta;
    [SerializeField]
    private GameObject minicargadora;
    [SerializeField]
    private GameObject retroexcavadora;
    [Header("Imágenes misiones")]
    [SerializeField]
    private GameObject imgBienvenida;
    [SerializeField]
    private GameObject imgPrimeraMision;
    [SerializeField]
    private GameObject imgRecuerda;
    [SerializeField]
    private GameObject imgSegundaMision;
    [SerializeField]
    private GameObject imgTerceraMision;
    [SerializeField]
    private GameObject imgCuartaMision;
    [SerializeField]
    private GameObject imgQuintaMision;
    [SerializeField]
    private GameObject panelCorreo;
    [SerializeField]
    private GameObject panelAgradecimiento;
    [SerializeField]
    private GameObject imagenMisionSuperior;
    [SerializeField]
    private inventario inventario;
    [SerializeField]
    private GameObject panelFinalInfo;
    private FireBaseControllerMisiones fireBaseControllerMisiones;
    public bool puedeGuardar;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]

    // Start is called before the first frame update

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    void Awake()
    {
        fireBaseControllerMisiones = GameObject.Find("ControllerMisionesFirebase").GetComponent<FireBaseControllerMisiones>();
    }
    void Start()
    {
        panel.SetActive(false);
        txtobjetevo.text = "";
        waypoint.SetActive(false);
        ripple.SetActive(false);
        caballetes.SetActive(false);
        panelHerramientas.SetActive(false);
        panelRespuestas.SetActive(false);
        volqueta.SetActive(false);
        minicargadora.SetActive(false);
        retroexcavadora.SetActive(false);
        personajeAyuda.SetActive(false);
        imgBienvenida.SetActive(true);
        imgPrimeraMision.SetActive(false);
        imgRecuerda.SetActive(false);
        imgSegundaMision.SetActive(false);
        imgTerceraMision.SetActive(false);
        imgCuartaMision.SetActive(false);
        imgQuintaMision.SetActive(false);
        panelPrimeraMision.SetActive(false);
 
        panelSegundaMision.SetActive(false);
        panelTerceraMision.SetActive(false);
        panelCuartaMision.SetActive(false);
        panelQuintaMision.SetActive(false);
        panelCorreo.SetActive(false);
        panelAgradecimiento.SetActive(false);
        imagenMisionSuperior.SetActive(false);
        inventario.btnAnterior.SetActive(false);
        panelFinalInfo.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown("e") && entro)
        {
            interactuar = !interactuar;

            if (interactuar)
            {
                pararJuego(entro, 0);
                Cursor.lockState = CursorLockMode.None;
                panel.SetActive(true);
                inventario.panelAyuda.SetActive(false);
            }
            else
            {

                panel.SetActive(false);
                pararJuego(false, 1);
                Cursor.lockState = CursorLockMode.Locked;

            }
        }

        if (nivelar && contClick == 3)
        {
            panelPrimeraMision.SetActive(false);
            imgPrimeraMision.SetActive(false);
            imgRecuerda.SetActive(false);
            panelAgradecimiento.SetActive(true);
            imagenMisionSuperior.SetActive(false);
            panelCorreo.SetActive(false);
            inventario.btnSiguiente.interactable = true;
        }
        if (primeraParte && contClick == 5)
        {
            panelSegundaMision.SetActive(false);
            imgSegundaMision.SetActive(false);
            panelAgradecimiento.SetActive(true);
            panelCorreo.SetActive(false);
            imagenMisionSuperior.SetActive(false);
        }
        if (mCaballetes && contClick == 7)
        {
            panelTerceraMision.SetActive(false);
            imgTerceraMision.SetActive(false);
            panelAgradecimiento.SetActive(true);
            imagenMisionSuperior.SetActive(false);
            panelCorreo.SetActive(false);
            inventario.btnSiguiente.interactable = true;
        }
        if (mSosenimiento && contClick == 9)
        {
            panelCuartaMision.SetActive(false);
            imgCuartaMision.SetActive(false);
            panelAgradecimiento.SetActive(true);
            imagenMisionSuperior.SetActive(false);
            panelCorreo.SetActive(false);
            inventario.btnSiguiente.interactable = true;
        }
        if (mSostenimientosReady && contClick == 11)
        {
            panelQuintaMision.SetActive(false);
            imgQuintaMision.SetActive(false);
            panelFinalInfo.SetActive(true);
            imagenMisionSuperior.SetActive(false);
            panelCorreo.SetActive(false);
            inventario.btnSiguiente.interactable = true;
        }

        if (!couroutineStarted1 && !mision1Control) {
            StartCoroutine(CorrutinaMision1(1));
        }
        if (!couroutineStarted2 && !mision2Control) {
            StartCoroutine(CorrutinaMision2(1));
        }
        if (!couroutineStarted3 && !mision3Control) {
            StartCoroutine(CorrutinaMision3(1));
        }
        if (!couroutineStarted4 && !mision4Control) {
            StartCoroutine(CorrutinaMision4(1));
        }
        if (!couroutineStarted5 && !mision5Control) {
            StartCoroutine(CorrutinaMision5(1));
        }

    }


    private void mostrarAnterior()
    {
        if (contClick > 0)
        {
            inventario.btnAnterior.SetActive(true);
        }
        else
        {
            inventario.btnAnterior.SetActive(false);


        }
    }
    //Presentamos un pequeño mensaje para indicar que debe presionar
    private void OnGUI()
    {
        if (entro)
        {
            panelPresione.SetActive(true);
        }
        else
        {
            panelPresione.SetActive(false);
        }
    }
    public void pararJuego(bool estado, int time)
    {

        fpsScirpt = GameObject.FindGameObjectWithTag("Player").GetComponent<FirstPersonController>();
        Time.timeScale = time;
        fpsScirpt.enabled = !estado;
        Cursor.visible = estado;

    }
    public void siguiente()
    {
        contClick++;
        cambiarConversacion(contClick);
    }
    public void anterior()
    {
        contClick--;
        cambiarConversacion(contClick);
    }
    private void cambiarConversacion(int nroConversacion)
    {


        if (!nivelar && !primeraParte)
        {
            switch (nroConversacion)
            {
                case 0:
                    imgBienvenida.SetActive(true);
                    imgPrimeraMision.SetActive(false);
                    imgRecuerda.SetActive(false);
                    inventario.btnAnterior.SetActive(false);
                    inventario.btnSiguiente.interactable = true;
                    break;
                

                case 1:
                    imgBienvenida.SetActive(false);
                    imgPrimeraMision.SetActive(true);
                    imgRecuerda.SetActive(false);
                    inventario.btnAnterior.SetActive(false);
                    inventario.btnAnterior.SetActive(true);
                    break;

                case 2:
                    imgBienvenida.SetActive(false);
                    imgPrimeraMision.SetActive(false);
                    imgRecuerda.SetActive(true);
                    inventario.btnAnterior.SetActive(true);
                    break;

                case 3:
                    pararJuego(false, 1);
                    panelPrimeraMision.SetActive(true);
                    panel.SetActive(false);
                    waypoint.SetActive(false);
                    ripple.SetActive(true);
                    txtobjetevo.text = "Limpia el área";
                    panelHerramientas.SetActive(true);
                    fase1.SetActive(true);
                    volqueta.SetActive(true);
                    minicargadora.SetActive(true);
                    panelCorreo.SetActive(true);
                    imagenMisionSuperior.SetActive(true);
                    inventario.btnSiguiente.onClick.RemoveAllListeners();
                    inventario.btnSiguiente.interactable = false;
                    interactuar = false;
                    puedeGuardar = true;
                    if (!inventario.mision1Control) {
                        clic1 = true;
                    }
                    break;
            }
        }

        if (nivelar && !primeraParte)
        {
            switch (nroConversacion)
            {
                case 4:
                    panel.SetActive(true);
                    panelAgradecimiento.SetActive(false);
                    imgSegundaMision.SetActive(true);
                    inventario.panelAyuda.SetActive(false);
                    break;
                case 5:
                    pararJuego(false, 1);
                    panel.SetActive(false);
                    panelSegundaMision.SetActive(true);
                    txtobjetevo.text = "Nivelación";
                    inventario.btnSiguiente.onClick.RemoveAllListeners();
                    inventario.btnSiguiente.interactable = false;
                    panelHerramientas.SetActive(true);
                    mNivelar = true;
                    imagenMisionSuperior.SetActive(true);
                    panelCorreo.SetActive(true);
                    interactuar = false;
                    clic2 = true;
                    puedeGuardar = true;
                    if (mNivelar == true)
                    {
                        volqueta.SetActive(false);
                        minicargadora.SetActive(false);
                    }
                    if (!inventario.mision2Control) {
                        clic2 = true;
                    }
                    break;
            }
        }

        if (primeraParte)
        {
            switch (nroConversacion)
            {
                case 6:
                    inventario.panelDatos.SetActive(false);
                    inventario.panelAyuda.SetActive(false);
                    panel.SetActive(true);
                    panelRespuestas.SetActive(false);
                    panelHerramientas.SetActive(false);
                    panelAgradecimiento.SetActive(false);
                    imgTerceraMision.SetActive(true);
                    break;
                case 7:
                    pararJuego(false, 1);
                    panel.SetActive(false);
                    interactuar = false;
                    panelTerceraMision.SetActive(true);
                    imagenMisionSuperior.SetActive(true);
                    panelCorreo.SetActive(true);
                    txtobjetevo.text = "Replanteo";
                    inventario.btnSiguiente.onClick.RemoveAllListeners();
                    inventario.btnSiguiente.interactable = false;
                    caballetes.SetActive(true);
                    panelHerramientas.SetActive(true);
                    entramosCaballete = true;
                    puedeGuardar = true;
                    if (!inventario.mision3Control) {
                        clic3 = true;
                    }
                    break;
            }
        }

        if (mCaballetes)
        {
            switch (nroConversacion)
            {
                case 8:
                    panel.SetActive(true);
                    panelHerramientas.SetActive(false);
                    panelAgradecimiento.SetActive(false);
                    imgCuartaMision.SetActive(true);
                    inventario.panelAyuda.SetActive(false);
                    break;
                case 9:
                    pararJuego(false, 1);
                    panel.SetActive(false);
                    interactuar = false;
                    panelCuartaMision.SetActive(true);
                    imagenMisionSuperior.SetActive(true);
                    panelCorreo.SetActive(true);
                    txtobjetevo.text = "Excavaciones";
                    inventario.btnSiguiente.onClick.RemoveAllListeners();
                    inventario.btnSiguiente.interactable = false;
                    panelHerramientas.SetActive(true);
                    mExcavar = true;
                    personajeAyuda.SetActive(true);
                    puedeGuardar = true;
                    if (!inventario.mision4Control) {
                        clic4 = true;
                    }
                    if (mExcavar == true)
                    {
                        retroexcavadora.SetActive(true);
                    }
                    break;
            }
        }


        if (mSosenimiento)
        {
            switch (nroConversacion)
            {
                case 10:
                    panel.SetActive(true);
                    panelHerramientas.SetActive(false);
                    panelAgradecimiento.SetActive(false);
                    imgQuintaMision.SetActive(true);
                    inventario.panelAyuda.SetActive(false);
                    break;
                case 11:
                    pararJuego(false, 1);
                    panel.SetActive(false);
                    interactuar = false;
                    panelQuintaMision.SetActive(true);
                    imagenMisionSuperior.SetActive(true);
                    panelCorreo.SetActive(true);
                    txtobjetevo.text = "Sostenimiento";
                    inventario.btnSiguiente.onClick.RemoveAllListeners();
                    inventario.btnSiguiente.interactable = false;
                    panelHerramientas.SetActive(true);
                    retroexcavadora.SetActive(false);
                    volqueta.SetActive(false);
                    sostenimientosReady = true;
                    puedeGuardar = true;
                    if (!inventario.mision5Control) {
                        clic5 = true;
                    }
                    break;

            }
        }
        if (mSostenimientosReady)
        {
            switch (nroConversacion)
            {
                case 12:
                    pararJuego(false, 1);
                    panelFinalInfo.SetActive(false);
                    panelHerramientas.SetActive(false);
                    inventario.panelAyuda.SetActive(false);
                    inventario.btnSiguiente.interactable = false;
                    panel.SetActive(false);
                    inventario.btnSiguiente.gameObject.SetActive(false);
                    puedeGuardar = true;
                    break;
            }
        }
    }
    private void darFuncionBtn()
    {
        interactuar = false;
        panel.SetActive(false);
        pararJuego(false, 1);
        Cursor.lockState = CursorLockMode.Locked;

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            entro = true;
        }


    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            entro = false;
        }
    }

    IEnumerator CorrutinaMision1(int sec)
    {

        if (clic1)
        {
            couroutineStarted1 = true;
            yield return new WaitForSeconds(sec);
            num1++;
            couroutineStarted1 = false;

            if (num1 == 2)
            {
                FireBaseControllerMisiones.GetResultadoMisiones(DataUsuarios.Instance.username, "Mision_1,", misiones =>
                {

                    if (!misiones.ContainsKey("Mision_1"))
                    {
                        fireBaseControllerMisiones.OnSaveDataMisiones(1, "Mision_1", "Limpiar el área", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null,"No finalizado", () => { });
                        fireBaseControllerMisiones.CreateEmptyControlPoint(gameObject);
                    }
                    else
                    {
                        FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_1", misionesRes =>
                        {
                            if (misionesRes.ContainsKey($"intento{misionesRes.Last().Value.id.ToString("D4")}"))
                            {
                                fireBaseControllerMisiones.OnSaveDataMisiones(misionesRes.Last().Value.id + 1, "Mision_1", "Limpiar el área", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null,"No finalizado", () => { });
                                fireBaseControllerMisiones.CreateEmptyControlPoint(gameObject);
                            }
                        });
                    }

                });
                
            }
            yield break;
        }
    }
    IEnumerator CorrutinaMision2(int sec)
    {

        if (clic2)
        {
            couroutineStarted2 = true;
            yield return new WaitForSeconds(sec);
            num2++;
            couroutineStarted2 = false;

            if (num2 == 2)
            {
                FireBaseControllerMisiones.GetResultadoMisiones(DataUsuarios.Instance.username, "Mision_2,", misiones =>
                {

                    if (!misiones.ContainsKey("Mision_2"))
                    {
                        fireBaseControllerMisiones.OnSaveDataMisiones(1, "Mision_2", "Nivelación", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null,"No finalizado", () => { });
                        fireBaseControllerMisiones.CreateEmptyControlPoint(gameObject);
                    }
                    else
                    {
                        FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_2", misionesRes =>
                        {
                            if (misionesRes.ContainsKey($"intento{misionesRes.Last().Value.id.ToString("D4")}"))
                            {
                                fireBaseControllerMisiones.OnSaveDataMisiones(misionesRes.Last().Value.id + 1, "Mision_2", "Nivelación", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null,"No finalizado", () => { });
                                fireBaseControllerMisiones.CreateEmptyControlPoint(gameObject);
                            }
                        });
                    }

                });
                
            }
            yield break;
        }
    }
    IEnumerator CorrutinaMision3(int sec)
    {

        if (clic3)
        {
            couroutineStarted3 = true;
            yield return new WaitForSeconds(sec);
            num3++;
            couroutineStarted3 = false;

            if (num3 == 2)
            {
                FireBaseControllerMisiones.GetResultadoMisiones(DataUsuarios.Instance.username, "Mision_3,", misiones =>
                {

                    if (!misiones.ContainsKey("Mision_3"))
                    {
                        
                        fireBaseControllerMisiones.OnSaveDataMisiones(1, "Mision_3", "Replanteo", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null,"No finalizado", () => { });
                        fireBaseControllerMisiones.CreateEmptyControlPoint(gameObject);
                    }
                    else
                    {
                        FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_3", misionesRes =>
                        {
                            if (misionesRes.ContainsKey($"intento{misionesRes.Last().Value.id.ToString("D4")}"))
                            {
                                fireBaseControllerMisiones.OnSaveDataMisiones(misionesRes.Last().Value.id + 1, "Mision_3", "Replanteo", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null,"No finalizado", () => { });
                                fireBaseControllerMisiones.CreateEmptyControlPoint(gameObject);
                            }
                        });
                    }

                });
                
            }
            yield break;
        }
    }
    IEnumerator CorrutinaMision4(int sec)
    {

        if (clic4)
        {
            couroutineStarted4 = true;
            yield return new WaitForSeconds(sec);
            num4++;
            couroutineStarted4 = false;

            if (num4 == 2)
            {
                FireBaseControllerMisiones.GetResultadoMisiones(DataUsuarios.Instance.username, "Mision_4,", misiones =>
                {

                    if (!misiones.ContainsKey("Mision_4"))
                    {
                        fireBaseControllerMisiones.OnSaveDataMisiones(1, "Mision_4", "Excavaciones", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null,"No finalizado", () => { });
                        fireBaseControllerMisiones.CreateEmptyControlPoint(gameObject);
                    }
                    else
                    {
                        FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_4", misionesRes =>
                        {
                            if (misionesRes.ContainsKey($"intento{misionesRes.Last().Value.id.ToString("D4")}"))
                            {
                                fireBaseControllerMisiones.OnSaveDataMisiones(misionesRes.Last().Value.id + 1, "Mision_4", "Excavaciones", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null,"No finalizado", () => { });
                                fireBaseControllerMisiones.CreateEmptyControlPoint(gameObject);
                            }
                        });
                    }

                });
                
            }
            yield break;
        }
    }
    IEnumerator CorrutinaMision5(int sec)
    {

        if (clic5)
        {
            couroutineStarted5 = true;
            yield return new WaitForSeconds(sec);
            num5++;
            couroutineStarted5 = false;

            if (num5 == 2)
            {
                FireBaseControllerMisiones.GetResultadoMisiones(DataUsuarios.Instance.username, "Mision_5,", misiones =>
                {

                    if (!misiones.ContainsKey("Mision_5"))
                    {
                        fireBaseControllerMisiones.OnSaveDataMisiones(1, "Mision_5", "Sostenimientos", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null,"No finalizado", () => { });
                        fireBaseControllerMisiones.CreateEmptyControlPoint(gameObject);
                    }
                    else
                    {
                        FireBaseControllerMisiones.GetResultado(DataUsuarios.Instance.username, "Mision_5", misionesRes =>
                        {
                            if (misionesRes.ContainsKey($"intento{misionesRes.Last().Value.id.ToString("D4")}"))
                            {
                                fireBaseControllerMisiones.OnSaveDataMisiones(misionesRes.Last().Value.id + 1, "Mision_5", "Sostenimientos", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null,"No finalizado", () => { });
                                fireBaseControllerMisiones.CreateEmptyControlPoint(gameObject);
                            }
                        });
                    }

                });
                
            }
            yield break;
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
}
