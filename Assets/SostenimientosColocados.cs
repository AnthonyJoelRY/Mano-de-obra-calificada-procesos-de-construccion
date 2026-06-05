using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SostenimientosColocados : MonoBehaviour
{
    [SerializeField]
    private bool[] listaSostenimientos;
    [SerializeField]
    private GameObject[] listaVarillas;
    [SerializeField]
    private int colocarCaballete1;
    [SerializeField]
    private GameObject panelSeleccionarSostenimiento;
    [SerializeField]
    private GameObject panelColocarSostenimiento;
    [SerializeField]
    private GameObject checkSeleccionarSostenimiento;
    [SerializeField]
    private GameObject checkColocarSostenimiento;
    public bool recogioSostenimiento;
    [SerializeField]
    private AgarrarObjeto agarrarObjeto;
    [SerializeField]
    private inventario inventario;
    [SerializeField]
    private interaccionNPC interaccion;

    void Start()
    {
        panelSeleccionarSostenimiento.SetActive(false);
        panelColocarSostenimiento.SetActive(false);
        checkSeleccionarSostenimiento.SetActive(false);
        checkColocarSostenimiento.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        anadirVarilla();
        if (interaccion.sostenimientosReady) {
            panelSeleccionarSostenimiento.SetActive(true);
            panelColocarSostenimiento.SetActive(true);
            recogioSostenimiento = agarrarObjeto.cogioSostenimiento;
            if (recogioSostenimiento) {
                checkSeleccionarSostenimiento.SetActive(true);
            } else {
                checkSeleccionarSostenimiento.SetActive(false);
            }
            if (inventario.cantSostenimientos >= 1) {
                checkColocarSostenimiento.SetActive(true);
            }
            if (inventario.cantSostenimientos == 12) {
                panelSeleccionarSostenimiento.SetActive(false);
                panelColocarSostenimiento.SetActive(false);
                checkSeleccionarSostenimiento.SetActive(false);
                checkColocarSostenimiento.SetActive(false);
            }
        }
    }

    public void comprbarSostenimiento(int valor)
    {
        colocarCaballete1 = valor;
        valor = valor - 1;
        listaSostenimientos[valor] = true;
    }
    public void anadirVarilla()
    {
        if (listaSostenimientos[0] && listaSostenimientos[1])
        {
            listaVarillas[0].SetActive(true);
        }
        if (listaSostenimientos[2] && listaSostenimientos[3])
        {
            listaVarillas[1].SetActive(true);
        }
        if (listaSostenimientos[4] && listaSostenimientos[5])
        {
            listaVarillas[2].SetActive(true);
        }
        if (listaSostenimientos[6] && listaSostenimientos[7])
        {
            listaVarillas[3].SetActive(true);
        }
        if (listaSostenimientos[8] && listaSostenimientos[9])
        {
            listaVarillas[4].SetActive(true);
        } 
            if(listaSostenimientos[9] && listaSostenimientos[10])
        {
            listaVarillas[5].SetActive(true);
        }
    }
}
