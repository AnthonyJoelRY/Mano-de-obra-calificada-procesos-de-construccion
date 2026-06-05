using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuitarMaleza : MonoBehaviour
{
    public bool escombro1, escombro2, escombro3, canExcavar;
    public GameObject gameobjectMaleza;
    [SerializeField]
    private inventario inventario;
    [SerializeField]
    private GameObject panelIncorrecta;
    [SerializeField]
    private GameObject tierraQuitada;
    Animator animator;
    void Start()
    {
        animator = GetComponent<Animator>();
        panelIncorrecta.SetActive(false);
        tierraQuitada.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if (escombro1)
            {
                if (gameObject.tag == "Herramienta 3" && gameobjectMaleza.name == "Roca")
                {
                    animator.SetBool("picar", true);
                    animator.SetBool("picarNone", false);
                    Destroy(gameobjectMaleza);
                    escombro1 = false;
                    inventario.cantidadEscombrosRecogidos++;
                    panelIncorrecta.SetActive(false);
                } else
                {
                    panelIncorrecta.SetActive(true);
                    StartCoroutine(mostrarError());
                }  
            } else if (escombro2)
            {
                if (gameObject.tag == "Herramienta 4" && gameobjectMaleza.name == "Maleza")
                {
                    animator.SetBool("rastrillar", true);
                    animator.SetBool("rastrillarNone", false);
                    Destroy(gameobjectMaleza);
                    escombro2 = false;
                    inventario.cantidadEscombrosRecogidos++;
                    panelIncorrecta.SetActive(false);
                }
                else
                {
                    panelIncorrecta.SetActive(true);
                    StartCoroutine(mostrarError());
                }
            }
            else if (escombro3)
            {
                if (gameObject.tag == "Herramienta 5")
                {
                    animator.SetBool("palaQuitar", true);
                    animator.SetBool("palaNone", false);
                    Destroy(gameobjectMaleza);
                    escombro3 = false;
                    inventario.cantidadEscombrosRecogidos++;
                    panelIncorrecta.SetActive(false);
                }
                else
                {
                    panelIncorrecta.SetActive(true);
                    StartCoroutine(mostrarError());
                }
            } else if (canExcavar)
            {
                if (gameObject.tag == "excavadora")
                {
                    if (Input.GetKeyDown(KeyCode.Mouse0))
                    {
                        inventario.cantExcavaciones = 1;
                        tierraQuitada.SetActive(true);
                        animator.SetBool("Excavar", true);
                        animator.SetBool("ExcavarNone", false);
                        canExcavar = false;
                        this.gameObject.GetComponent<ControllerRetro>().cargado = true;
                        this.gameObject.GetComponent<ControllerRetro>().canRetirarRetro = false;
                        panelIncorrecta.SetActive(false);
                    }
                }
            }

        }
        else
        {
            animator.SetBool("picar", false);
            animator.SetBool("picarNone", true);
            animator.SetBool("rastrillar", false);
            animator.SetBool("rastrillarNone", true);
            animator.SetBool("palaQuitar", false);
            animator.SetBool("palaNone", true);
            animator.SetBool("hacha_si", false);
            animator.SetBool("hacha_no", true);
            animator.SetBool("machete_si", false);
            animator.SetBool("machete_no", true);
            animator.SetBool("Excavar", false);
            animator.SetBool("ExcavarNone", true);
            animator.SetBool("hacha_si", false);
            animator.SetBool("hacha_no", true);
            animator.SetBool("machete_si", false);
            animator.SetBool("machete_no", true);
        }
    }

    
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "escombro1")
        {
            escombro1 = true;
        } else if (other.gameObject.tag == "escombro2" || other.gameObject.tag == "escombro3")
        {
            escombro2 = true;
        } else if (other.gameObject.tag == "escombro4")
        {
            escombro3 = true;           
        } else if (other.gameObject.tag == "WayPointTierraExcavadora")
        {
            canExcavar = true;
        }
        gameobjectMaleza = other.gameObject;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "escombro1")
        {
            escombro1 = false;
        }
        else if (other.gameObject.tag == "escombro2" || other.gameObject.tag == "escombro3")
        {
            escombro2 = false;
        }
        else if (other.gameObject.tag == "escombro4")
        {
            escombro3 = false;
        }
         else if (other.gameObject.tag == "WayPointTierraExcavadora")
        {
            canExcavar = false;
        }
        gameobjectMaleza = null;
    }

    IEnumerator mostrarError ()
    {
        yield return new WaitForSeconds(1f);
        panelIncorrecta.SetActive(false);
    }
}
