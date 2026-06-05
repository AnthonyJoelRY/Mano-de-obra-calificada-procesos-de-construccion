using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class quitarEscombrosRetro : MonoBehaviour
{
    public bool canExcavar;
    public GameObject objeto;
    [SerializeField]
    private inventario inventario;
    [SerializeField]
    private GameObject tierraQuitada;
    public GameObject panelEntrarRetro;
    public GameObject panelEscombrosRetirados;
    public GameObject checkEntrarRetro;
    [SerializeField]
    private interaccionNPC interaccion;
    Animator animator;

    void Start()
    {
        panelEntrarRetro.SetActive(false);
        panelEscombrosRetirados.SetActive(false);
        checkEntrarRetro.SetActive(false);
        tierraQuitada.SetActive(false);
        animator = GetComponent<Animator>();
    }

    
    void Update()
    {
        if (interaccion.mExcavar) {
            panelEntrarRetro.SetActive(true);
            panelEscombrosRetirados.SetActive(true);
        }
        if (Input.GetKeyDown(KeyCode.Mouse0)) {
            if (canExcavar) {
                if (this.gameObject.tag == "excavadora") {
                    if (Input.GetKeyDown(KeyCode.Mouse0))
                        {
                        inventario.cantExcavaciones = 1;
                        tierraQuitada.SetActive(true);
                        animator.SetBool("Excavar", true);
                        animator.SetBool("ExcavarNone", false);
                        canExcavar = false;
                        this.gameObject.GetComponent<ControllerRetro>().cargado = true;
                        this.gameObject.GetComponent<ControllerRetro>().canRetirarRetro = false;
                    }
                }
            }
        } else {
            animator.SetBool("Excavar", false);
            animator.SetBool("ExcavarNone", true);
        }
        if (inventario.cantExcavaciones == 1) {
            panelEntrarRetro.SetActive(false);
            panelEscombrosRetirados.SetActive(false);
            checkEntrarRetro.SetActive(false);
        }
    }

    private void OnTriggerEnter (Collider other) {
        if (other.gameObject.tag == "WayPointTierraExcavadora") {
            canExcavar = true;
        }
        objeto = other.gameObject;
    }

    private void OnTriggerExit (Collider other) {
        if (other.gameObject.tag == "WayPointTierraExcavadora") {
            canExcavar = false;
        }
        objeto = null;
    }
}
