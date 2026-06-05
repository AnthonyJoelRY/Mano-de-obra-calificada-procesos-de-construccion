using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class caballetesColocados : MonoBehaviour
{
    [SerializeField]
    private int colocarCaballete1;
    public bool caballete1, caballete2, caballete3, caballete4, caballete5, caballete6, caballete7, caballete8;
    [SerializeField]
    private GameObject cuerda1, cuerda2, cuerda3, cuerda4;
    [SerializeField]
    private GameObject panelSeleccionarCaballete;
    [SerializeField]
    private GameObject panelColocarCaballete;
    [SerializeField]
    private GameObject checkSeleccionarCaballete;
    [SerializeField]
    private GameObject checkColocarCaballete;
    public bool recogioCaballete;
    [SerializeField]
    private AgarrarObjeto agarrarObjeto;
    [SerializeField]
    private inventario inventario;
    [SerializeField]
    private interaccionNPC interaccion; 

    void Start()
    {
        panelSeleccionarCaballete.SetActive(false);
        panelColocarCaballete.SetActive(false);
        checkSeleccionarCaballete.SetActive(false);
        checkColocarCaballete.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        anadirCuerda();
        if (interaccion.entramosCaballete) {
            panelSeleccionarCaballete.SetActive(true);
            panelColocarCaballete.SetActive(true);
            recogioCaballete = agarrarObjeto.cogioCaballete;
            if (recogioCaballete) {
                checkSeleccionarCaballete.SetActive(true);
            } else {
                checkSeleccionarCaballete.SetActive(false);
            }
            if (inventario.cantidadCaballetesColocados >= 1) {
                checkColocarCaballete.SetActive(true);
            }
            if (inventario.cantidadCaballetesColocados == 8) {
                panelSeleccionarCaballete.SetActive(false);
                panelColocarCaballete.SetActive(false);
                checkSeleccionarCaballete.SetActive(false);
                checkColocarCaballete.SetActive(false);
            }
        }
    }

  public void  comprobarCaballet(int valor)
    {
        switch (valor)
        {
            case 1:
                caballete1 = true;
                print("caballete1");
                break;
            case 2:
                caballete2 = true;
                print("caballete2");
                break;
            case 3:
                caballete3 = true;
                print("caballete3");
                break;
            case 4:
                caballete4 = true;
                print("caballete4");
                break;
            case 5:
                caballete5 = true;
                print("caballete5");
                break;
            case 6:
                caballete6 = true;
                print("caballete6");
                break;
            case 7:
                caballete7 = true;
                print("caballete7");
                break;
            case 8:
                caballete8 = true;
                print("caballete8");
                break;
        }
    }

    public void anadirCuerda() {
    if(caballete1 && caballete4)
        {
            cuerda1.SetActive(true);
        }
        if (caballete2 && caballete7)
        {
            cuerda3.SetActive(true);
        }
        if (caballete2 && caballete7)
        {
            cuerda3.SetActive(true);
        }
        if (caballete3 && caballete6)
        {
            cuerda4.SetActive(true);
        }
        if (caballete5 && caballete8)
        {
            cuerda2.SetActive(true);
        }
    }
}
