using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArbolCaer : MonoBehaviour
{
    public int nroGolpes1;
    public int nroGolpes2;
    public int golpeRecibidos1;
    public int golpeRecibidos2;
    private Rigidbody rb;
    private bool corto;
    public bool arbolCaido;
    [SerializeField]
    private GameObject herramientaIncorrecta;
    [SerializeField]
    private inventario inventario;
    [SerializeField]
    private ParticleSystem m_particleSystem = null;
    Animator animator;
    public bool colisionArbol1;
    public bool colisionArbol2;
    public GameObject hachaGameObject;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        herramientaIncorrecta.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if (colisionArbol1)
            {
                if (hachaGameObject.name == "Hacha")
                {
                    m_particleSystem.Play();
                    golpeRecibidos1 += 1; //Suma 1 a los golpes recibidos.
                    if (golpeRecibidos1 == nroGolpes1)//Si han tocado al jugador el número de balas necesarias.
                    {
                        arbolCaido = true;
                        rb.isKinematic = false;
                        inventario.cantidadArbolesCortados++;
                        StartCoroutine(cambiarArbol());
                    }
                    herramientaIncorrecta.SetActive(false);
                }
                else
                {
                    herramientaIncorrecta.SetActive(true);
                    StartCoroutine(mostrarError());
                }
            }
            else if (colisionArbol2)
            {
                if (hachaGameObject.name == "Hacha")
                {
                    m_particleSystem.Play();
                    golpeRecibidos2 += 1; //Suma 1 a los golpes recibidos.
                    if (golpeRecibidos2 == nroGolpes2)//Si han tocado al jugador el número de balas necesarias.
                    {
                        arbolCaido = true;
                        rb.isKinematic = false;
                        inventario.cantidadArbolesCortados++;
                        StartCoroutine(cambiarArbol());
                    }
                    herramientaIncorrecta.SetActive(false);
                }
                else
                {
                    herramientaIncorrecta.SetActive(true);
                    StartCoroutine(mostrarError());
                }
            }

        }

    }
    private void OnCollisionEnter(Collision collision)
    {

        if (collision.gameObject.name == "Hacha" && this.gameObject.name == "Arbol1")//Si toca con la herramienta". 
        {
            colisionArbol1 = true;
            hachaGameObject = collision.gameObject;
        }
        if (collision.gameObject.name == "Hacha" && this.gameObject.name == "Arbol2")//Si toca con la herramienta". 
        {
            colisionArbol2 = true;
            hachaGameObject = collision.gameObject;
        }
    }

    /// <summary>
    /// OnCollisionExit is called when this collider/rigidbody has
    /// stopped touching another rigidbody/collider.
    /// </summary>
    /// <param name="other">The Collision data associated with this collision.</param>
    void OnCollisionExit(Collision other)
    {
        if (other.gameObject.name == "Hacha" && this.gameObject.name == "Arbol1")
        {
            colisionArbol1 = false;
            hachaGameObject = null;
        }
        if (other.gameObject.name == "Hacha" && this.gameObject.name == "Arbol2")
        {
            colisionArbol2 = false;
            hachaGameObject = null;
        }
    }


    IEnumerator cambiarArbol()
    {
        yield return new WaitForSeconds(3f);
        rb.isKinematic = true;

    }

    IEnumerator mostrarError()
    {
        yield return new WaitForSeconds(1f);
        herramientaIncorrecta.SetActive(false);

    }
}
