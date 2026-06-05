using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cortarArbustos : MonoBehaviour
{
    public int nroGolpes;
    public int golpeRecividos;
    private Rigidbody rb;
    public bool corto;
    [SerializeField]
    private inventario inventario;
    [SerializeField]
    private GameObject herramientaIncorrecta;
    [SerializeField]
    private bool colision;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        herramientaIncorrecta.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {


        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if (colision)
            {
                golpeRecividos += 1; //Suma 1 a las balas disparadas.
                if (golpeRecividos == nroGolpes)//Si han tocado al jugador el número de balas necesarias.
                {
                    rb.isKinematic = false;
                    inventario.cantidaArbustosCortados++;
                    corto = true;
                    StartCoroutine(cambiarArbusto());
                }

            }
        }

    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Herramienta1")//Si toca el tag "bala". 
        {
            colision = true;
        }
        else if (collision.gameObject.tag == "Herramienta 3" || collision.gameObject.tag == "Herramienta 4" || collision.gameObject.tag == "Herramienta 5")
        {
            herramientaIncorrecta.SetActive(true);
            StartCoroutine(mostrarError());
        }
    }

    /// <summary>
    /// OnCollisionExit is called when this collider/rigidbody has
    /// stopped touching another rigidbody/collider.
    /// </summary>
    /// <param name="other">The Collision data associated with this collision.</param>
    void OnCollisionExit(Collision other)
    {
        if (other.gameObject.tag == "Herramienta1")
        {
            colision = false;
        }
    }

    IEnumerator cambiarArbusto()
    {
        yield return new WaitForSeconds(3.0f);
        rb.isKinematic = true;

    }
    IEnumerator mostrarError()
    {
        yield return new WaitForSeconds(1f);
        herramientaIncorrecta.SetActive(false);

    }
}
