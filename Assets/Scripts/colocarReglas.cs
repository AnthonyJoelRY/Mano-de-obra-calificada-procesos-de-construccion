using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class colocarReglas : MonoBehaviour
{

    [SerializeField]
    private interaccionNPC interaccion;
    [SerializeField]
    private GameObject nivelColocado;
    [SerializeField]
    private GameObject estacasColocado;
    [SerializeField]
    private inventario inventario;
    [SerializeField]
    private GameObject reglas;
    [SerializeField]
    private GameObject niveles;
    [SerializeField]
    private GameObject panelSeleccionarNivel;
    [SerializeField]
    private GameObject panelColocarNivel;
    [SerializeField]
    private GameObject checkSeleccionarNivel;
    [SerializeField]
    private GameObject checkColocarNivel;
    public bool recogioNivel;
    private AgarrarObjeto agarrarObjeto;
    // Start is called before the first frame update
    void Start()
    {
        //Instantiate(caballete, new Vector3(transform.position.x,0.75f,transform.position.z), transform.rotation);
        reglas.SetActive(false);
        niveles.SetActive(false);
        panelSeleccionarNivel.SetActive(false);
        panelColocarNivel.SetActive(false);
        checkSeleccionarNivel.SetActive(false);
        checkColocarNivel.SetActive(false);
        agarrarObjeto = this.gameObject.GetComponent<AgarrarObjeto>();
    }
    void Update()
    {
        
        if (interaccion.mNivelar)
        {
            reglas.SetActive(true);
        }

        if (inventario.cantEstacas == 2 && inventario.cantTierra == 1)
        {
            niveles.SetActive(true);
            panelSeleccionarNivel.SetActive(true);
            panelColocarNivel.SetActive(true);
            recogioNivel = agarrarObjeto.cogioNivel;
            if (recogioNivel) {
                checkSeleccionarNivel.SetActive(true);
            } else {
                checkSeleccionarNivel.SetActive(false);
            }
            if (inventario.cantNivel >= 1) {
                checkColocarNivel.SetActive(true);
            }
            if (inventario.cantNivel == 2) {
                panelSeleccionarNivel.SetActive(false);
                panelColocarNivel.SetActive(false);
                checkSeleccionarNivel.SetActive(false);
                checkColocarNivel.SetActive(false);
            }

        }
        if (interaccion.mExcavar)
        {
            reglas.SetActive(false);
        }
        nivelColocado = GameObject.Find("nivel_optico(Clone)");
        estacasColocado = GameObject.Find("Estaca(Clone)");
        
        if (interaccion.entramosCaballete)
        {
            Destroy(nivelColocado);
            reglas.SetActive(false);
            Destroy(estacasColocado);
        }
        
    }
}
