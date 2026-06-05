using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class carControllerVolqueta : MonoBehaviour
{
    private Rigidbody rb;
    public float velocityMove = 10;
    public float velocityRotation = 80.0f;
    public float x, y;
    public GameObject Player;
    public GameObject carcamera;
    public Transform exitpoint;
    public GameObject basura;
    public GameObject basuraArbol;
    public GameObject tierraRetro;
    public string enterkey = "f";
    public string exitkey = "r";
    //	private float oldpitch;
    public bool canenter;
    public bool incar;
    public bool cargado;
    private bool desactivar;
    public GameObject panelEscombro;
    public GameObject panelEscombroPendiente;
    public GameObject panelVehiculo;
    public bool arbolRecogido;
    [SerializeField]
    private TextMeshProUGUI mensajeVehiculo;
    [SerializeField]
    private inventario inventario;
    [SerializeField]
    private GameObject enteredImagen;
    [SerializeField]
    private GameObject outImagen;
    public AgarrarObjeto agarrarObj;
    public interaccionNPC interaccion;
    public activarHerramienta activar;
    public GameObject checkElimnado;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        basura.SetActive(false);
        basuraArbol.SetActive(false);
        panelEscombroPendiente.SetActive(false);
        panelVehiculo.SetActive(false);
        panelEscombro.SetActive(false);
        tierraRetro.SetActive(false);
        enteredImagen.SetActive(false);
        outImagen.SetActive(false);
        checkElimnado.SetActive(false);
    }

    void Update()
    {
        if (canenter == true)
        {
            enteredImagen.SetActive(true);
            outImagen.SetActive(false);
            if (Input.GetKeyDown(enterkey))
            {
                desactivarImagenesHerramientas(interaccion.nivelar, activar.valorObjeto);
                Player.transform.parent = exitpoint;
                Player.transform.localPosition = new Vector3(-1.5f, 0f, 0f);
                Player.SetActive(false);
                carcamera.SetActive(true);
                canenter = false;
                incar = true;
                panelVehiculo.SetActive(true);
                if (this.gameObject.tag == "volqueta") {
                    mensajeVehiculo.text = ("Estás manejando la volqueta");
                } else if (this.gameObject.tag == "Retro") {
                    mensajeVehiculo.text = ("Estás manejando la minicargadora Bobcat");
                }
            }
        } else {
            enteredImagen.SetActive(false);
            outImagen.SetActive(false);
            panelEscombroPendiente.SetActive(false);
            panelEscombro.SetActive(false);
        }
        if (incar == true)
        {
            enteredImagen.SetActive(false);
            outImagen.SetActive(true);
            y = Input.GetAxis("Vertical");
            x = Input.GetAxis("Horizontal");
            float rotation = Input.GetAxis("Horizontal") * velocityRotation;
            transform.Translate(0, 0, y * Time.deltaTime * velocityMove);
            transform.Rotate(0, x * Time.deltaTime * velocityRotation, 0);
            panelEscombroPendiente.SetActive(true);
            panelEscombro.SetActive(true);
                if (this.gameObject.tag == "volqueta" && cargado)
                {           
                    checkElimnado.SetActive(true);
                }
                else if (this.gameObject.tag == "volqueta" && !cargado)
                {
                    checkElimnado.SetActive(false);
                }
            if (Input.GetKeyDown(exitkey))
            {
                activarImagenesHerramientas(activar.valorObjeto, interaccion.nivelar);
                Player.SetActive(true);
                Player.transform.parent = null;
                carcamera.SetActive(false);
                canenter = false;
                incar = false;
                print("exited");
                enteredImagen.SetActive(false);
                outImagen.SetActive(false);
                panelEscombroPendiente.SetActive(false);
                panelEscombro.SetActive(false);
                panelVehiculo.SetActive(false);
                checkElimnado.SetActive(false);
            }

        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            canenter = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            canenter = false;
        }
    }

    public void desactivarImagenesHerramientas (bool nivelar, int value) {
        if (!nivelar && value > -1) {
            agarrarObj.activarHerramientas.desactivaHerramientaSeleccionada(value);
            agarrarObj.textoMision.text = ("Ninguna");
            agarrarObj.UIImagen.sprite = Resources.Load<Sprite>("Sprites/None");
        }
    }

    public void activarImagenesHerramientas (int value, bool nivelar) {
        if (!nivelar && value > -1) {
            agarrarObj.activarHerramientas.activaHerramientaSeleccionada(value);
            agarrarObj.activarHerramientasImagenesInt(value);
        }
    }
}
