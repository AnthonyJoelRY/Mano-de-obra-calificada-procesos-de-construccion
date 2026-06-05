using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class colocarTierra : MonoBehaviour
{
    [SerializeField]
    private interaccionNPC interaccion;
    [SerializeField]
    private inventario inventario;
    [SerializeField]
    private GameObject TierraWayPoint;
    [SerializeField]
    private GameObject Tierra;
    [SerializeField]
    private GameObject panelSeleccionarPala;
    [SerializeField]
    private GameObject panelColocarTierra;
    [SerializeField]
    private GameObject checkSeleccionarPala;
    public bool recogioPala;
    private AgarrarObjeto agarrarObjeto;
    // Start is called before the first frame update
    void Start()
    {
        Tierra.SetActive(false);
        TierraWayPoint.SetActive(false);
        panelSeleccionarPala.SetActive(false);
        panelColocarTierra.SetActive(false);
        checkSeleccionarPala.SetActive(false);
        agarrarObjeto = this.gameObject.GetComponent<AgarrarObjeto>();
    }

    // Update is called once per frame
    void Update()
    {
        if (interaccion.mNivelar && inventario.cantEstacas == 2)
        {
            Tierra.SetActive(true);
            TierraWayPoint.SetActive(true);
            panelSeleccionarPala.SetActive(true);
            panelColocarTierra.SetActive(true);
            recogioPala = agarrarObjeto.cogioPala;
            if (recogioPala) {
                checkSeleccionarPala.SetActive(true);
            } else {
                checkSeleccionarPala.SetActive(false);
            }
            if (inventario.cantTierra == 1)
            {
                Tierra.SetActive(false);
                panelSeleccionarPala.SetActive(false);
                panelColocarTierra.SetActive(false);
                checkSeleccionarPala.SetActive(false);
            }
        }
        
    }
}
