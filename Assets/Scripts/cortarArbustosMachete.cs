using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cortarArbustosMachete : MonoBehaviour
{
    [SerializeField] int nroGolpes1;
    [SerializeField] int nroGolpes2;
    public int golpeRecibidos1;
    public int golpeRecibidos2;
    public bool corto1;
    public bool corto2;
    [SerializeField]
    private inventario inventario;
    [SerializeField]
    private GameObject herramientaIncorrecta;
    public bool colisionArbusto1;
    public bool colisionArbusto2;
    public GameObject arbusto;
    // Start is called before the first frame update
    void Start()
    {
        herramientaIncorrecta.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if (colisionArbusto1)
            {
                if (arbusto.name == "Arbustos1")
                {
                    herramientaIncorrecta.SetActive(false);
                    golpeRecibidos1++;
                    if (golpeRecibidos1 == nroGolpes1)
                    {
                        arbusto.GetComponent<Rigidbody>().isKinematic = false;
                        inventario.cantidaArbustosCortados++;
                        corto1 = true;
                        StartCoroutine(cambiarArbusto(arbusto));
                    }
                }
                else
                {
                    herramientaIncorrecta.SetActive(true);
                    StartCoroutine(mostrarError());
                }
            }
            else
            if (colisionArbusto2)
            {
                if (this.gameObject.tag == "Herramienta1" && arbusto.name == "Arbustos2")
                {
                    herramientaIncorrecta.SetActive(false);
                    golpeRecibidos2++;
                    if (golpeRecibidos2 == nroGolpes2)
                    {
                        arbusto.GetComponent<Rigidbody>().isKinematic = false;
                        inventario.cantidaArbustosCortados++;
                        corto2 = true;
                    }
                }
            }
            else
            {
                herramientaIncorrecta.SetActive(true);
                StartCoroutine(mostrarError());
            }
        }
    }

    /// <summary>
    /// OnCollisionEnter is called when this collider/rigidbody has begun
    /// touching another rigidbody/collider.
    /// </summary>
    /// <param name="other">The Collision data associated with this collision.</param>
    void OnCollisionEnter(Collision other)
    {
        arbusto = other.gameObject;
        if (arbusto.name == "Arbustos1")
        {
            colisionArbusto1 = true;
        }
        if (arbusto.name == "Arbustos2")
        {
            colisionArbusto2 = true;
        }
    }

    /// <summary>
    /// OnTriggerExit is called when the Collider other has stopped touching the trigger.
    /// </summary>
    /// <param name="other">The other Collider involved in this collision.</param>
    void OnTriggerExit(Collider other)
    {
        arbusto = null;
        if (other.gameObject.name == "Arbustos1")
        {
            colisionArbusto1 = false;
        }
        if (other.gameObject.name == "Arbustos2")
        {
            colisionArbusto2 = false;
        }
    }
    /* IEnumerator cambiarArbusto()
    {
        yield return new WaitForSeconds(3.0f);
        rb.isKinematic = true;

    } */

    IEnumerator cambiarArbusto(GameObject gameObject)
    {
        yield return new WaitForSeconds(3.0f);
        gameObject.GetComponent<Rigidbody>().isKinematic = true;

    }

    IEnumerator mostrarError()
    {
        yield return new WaitForSeconds(1f);
        herramientaIncorrecta.SetActive(false);

    }
}
