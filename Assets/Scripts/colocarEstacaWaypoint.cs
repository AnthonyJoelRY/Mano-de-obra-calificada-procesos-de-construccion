using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class colocarEstacaWaypoint : MonoBehaviour
{
    [SerializeField]
    private interaccionNPC interaccion;
    [SerializeField]
    private GameObject estacas;
    [SerializeField]
    private inventario inventario;
    [SerializeField]
    private GameObject manguera;
    [SerializeField]
    private GameObject tierraColocada;
    [SerializeField]
    private GameObject panelAyudaCaer;
    public bool personajeCayo;
    [SerializeField]
    private GameObject panelSeleccionarEstacas;
    [SerializeField]
    private GameObject panelColocarEstacas;
    [SerializeField]
    private GameObject checkSeleccionarEstacas;
    [SerializeField]
    private GameObject checkColocarEstacas;
    public bool recogioEstaca;
    private AgarrarObjeto agarrarObjeto;

    // Start is called before the first frame update
    void Start()
    {
        estacas.SetActive(false);
        tierraColocada.SetActive(false);
        manguera.SetActive(false);
        panelAyudaCaer.SetActive(false);
        panelSeleccionarEstacas.SetActive(false);
        panelColocarEstacas.SetActive(false);
        checkSeleccionarEstacas.SetActive(false);
        checkColocarEstacas.SetActive(false);
        agarrarObjeto = this.gameObject.GetComponent<AgarrarObjeto>();
    }

    // Update is called once per frame
    void Update()
    {
        if (interaccion.mNivelar)
        {
            estacas.SetActive(true);
            panelSeleccionarEstacas.SetActive(true);
            panelColocarEstacas.SetActive(true);
            recogioEstaca = agarrarObjeto.cogioEstaca;
            if (recogioEstaca) {
                checkSeleccionarEstacas.SetActive(true);
            } else {
                checkSeleccionarEstacas.SetActive(false);
            }
            if (inventario.cantEstacas >= 1) {
                
                checkColocarEstacas.SetActive(true);
            }
            if (inventario.cantEstacas == 2) {
                panelSeleccionarEstacas.SetActive(false);
                panelColocarEstacas.SetActive(false);
                checkSeleccionarEstacas.SetActive(false);
                checkColocarEstacas.SetActive(false);
            }
            if (inventario.cantTierra == 1)
            {
                manguera.SetActive(true);
            }
        }

        if (interaccion.entramosCaballete == true)
        {
            estacas.SetActive(false);
            manguera.SetActive(false);
        }

        if (personajeCayo == true)
        {
            panelAyudaCaer.SetActive(true);
        } else
        {
            panelAyudaCaer.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "ayudaCaer")
        {
            personajeCayo = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "ayudaCaer")
        {
            personajeCayo = false;
        }
    }
}
