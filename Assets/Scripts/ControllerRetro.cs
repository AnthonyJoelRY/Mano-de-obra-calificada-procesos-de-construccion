using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ControllerRetro : MonoBehaviour
{
    private Rigidbody rb;
    public bool canRetirarRetro;

    public float velocityMove = 10;
    public float velocityRotation = 80.0f;
    public float x, y;
    public GameObject Player;
    public GameObject carcamera;
    public Transform exitpoint;
    [SerializeField]
    private GameObject enteredImagen;
    [SerializeField]
    private GameObject outImagen;
    [SerializeField]
    private GameObject panelTierra;
    [SerializeField]
    private TextMeshProUGUI tierraText;
    [SerializeField]
    private GameObject PanelRetroIndicaciones;
    [SerializeField]
    private GameObject panelTierraOut;
    [SerializeField]
    private TextMeshProUGUI mensajeVehiculo;
    [SerializeField]
    private GameObject panelVehiculoRetro;

    public string enterkey = "f";
    public string exitkey = "r";
    //	private float oldpitch;
    public bool canenter;
    public bool incarRetro;
    public bool cargado;
    // Start is called before the first frame update


    [Header("Audio")]
    [SerializeField] private AudioClip sonidoAvanzar; // Asigna el clip de audio para avanzar en el Inspector
    [SerializeField] private AudioClip sonidoRetroceder; // Asigna el clip de audio para retroceder en el Inspector
    private AudioSource audioSource; // Referencia al componente AudioSource
    void Start()
    {
        carcamera.SetActive(false);
        panelTierra.SetActive(false);
        PanelRetroIndicaciones.SetActive(false);
        panelTierraOut.SetActive(false);
        enteredImagen.SetActive(false);
        outImagen.SetActive(false);
        panelVehiculoRetro.SetActive(false);

        // Obtén la referencia al componente AudioSource
        audioSource = GetComponent<AudioSource>();

        // Asegúrate de que el AudioSource existe
        if (audioSource == null)
        {
            Debug.LogError("No se encontró un AudioSource en este GameObject.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (canenter == true)
        {
            enteredImagen.SetActive(true);
            outImagen.SetActive(false);
            if (Input.GetKeyDown(enterkey))
            {
                panelVehiculoRetro.SetActive(true);
                mensajeVehiculo.text = "Estás manejando la retroexcavadora";
                Player.transform.parent = exitpoint;
                Player.transform.localPosition = new Vector3(-1.5f, 0f, 0f);
                Player.SetActive(false);
                carcamera.SetActive(true);
                canenter = false;
                incarRetro = true;
                //this.gameObject.GetComponent<quitarEscombrosRetro>().checkEntrarRetro.SetActive(true);
                print("entered");
            }
        }
        else
        {
            enteredImagen.SetActive(false);
            outImagen.SetActive(false);
        }
        if (incarRetro == true)
        {
            enteredImagen.SetActive(false);
            outImagen.SetActive(true);
            //print("Puede manejar");
            y = Input.GetAxis("Vertical");
            x = Input.GetAxis("Horizontal");
            //
            // Determina si se avanza o se retrocede y reproduce el sonido correspondiente
            // Determina si se avanza o se retrocede y reproduce el sonido correspondiente
            if (y > 0)
            {
                // Avanzando
                ReproducirSonido(sonidoAvanzar);
            }
            else if (y < 0)
            {
                // Retrocediendo
                ReproducirSonido(sonidoRetroceder);
            }
            else
            {
                // No se mueve, entonces pausa el sonido
                PausarSonido();
            }
            //
            float rotation = Input.GetAxis("Horizontal") * velocityRotation;
            transform.Translate(y * Time.deltaTime * velocityMove, 0, 0);
            transform.Rotate(0, x * Time.deltaTime * velocityRotation, 0);
          
            //panelVehiculo.SetActive(true);
            if (Input.GetKeyDown(exitkey))
            {
                panelVehiculoRetro.SetActive(false);
                Player.SetActive(true);
                Player.transform.parent = null;
                carcamera.SetActive(false);
                canenter = false;
                incarRetro = false;
                print("exited");
                enteredImagen.SetActive(false);
                outImagen.SetActive(false);
                this.gameObject.GetComponent<quitarEscombrosRetro>().checkEntrarRetro.SetActive(false);
            }

        }
        if (cargado == true)           
        {
            PanelRetroIndicaciones.SetActive(false);
            //panelTierra.SetActive(true);
            //tierraText.text = "Has recolectado tierra en la retroexcavadora, por favor, dirígete hacia la " +
                //"volqueta para depositar la misma";
        } else
        {
            panelTierra.SetActive(false);
        }

        if (canRetirarRetro == true)
        {
            PanelRetroIndicaciones.SetActive(true);
        } else
        {
            PanelRetroIndicaciones.SetActive(false);
        }
    }



    // Función para reproducir el sonido
    private void ReproducirSonido(AudioClip sonido)
    {
        if (sonido != null && audioSource != null)
        {
            if (audioSource.clip != sonido) // Si el clip actual no es el que se va a reproducir
            {
                audioSource.clip = sonido; // Asigna el clip al AudioSource
                audioSource.loop = true; // Pon el loop en true
                audioSource.Play(); // Reproduce el sonido
            }
            else if (!audioSource.isPlaying) // Si el clip es el mismo pero no está reproduciéndose
            {
                audioSource.Play(); // Asegura que se reproduzca
            }
        }
    }

    // Función para pausar el sonido
    private void PausarSonido()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Pause(); // Pausa el sonido
        }
    }



    void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            canenter = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "WayPointTierraExcavadora")
        {
            canRetirarRetro = true;
        }
        if (other.gameObject.tag == "volqueta")
        {
            if (cargado == true)
            {
                gameObject.GetComponent<quitarEscombros>().tierraQuitada.SetActive(false);
                //gameObject.GetComponent<carController>().tierraRetro.SetActive(true);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            canenter = false;
        }
        if (other.gameObject.tag == "WayPointTierraExcavadora")
        {
            canRetirarRetro = false;
        }
    }
}


