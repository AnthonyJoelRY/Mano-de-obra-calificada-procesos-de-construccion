using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColocarSostenimiento : MonoBehaviour
{
    [SerializeField]
    private GameObject sostenimiento;
    [SerializeField]
    private bool recogioSostenimiento;
    [SerializeField]
    private AgarrarObjeto agarrarObjeto;
    public bool canColocar;
    [SerializeField]
    private int ubicacion;
    [SerializeField]
    private SostenimientosColocados cabaUbicado;
    [SerializeField]
    private inventario inventario;
    [SerializeField]
    private bool pos;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (canColocar)
        {
            if (Input.GetMouseButton(0))
            {
                if (pos)
                {
                    print("COLOCADO1");
                    GameObject clone1 = Instantiate(sostenimiento, new Vector3(transform.position.x, 2.33f, 39.3f), transform.rotation) as GameObject;
                    clone1.SetActive(true);
                    Destroy(this.gameObject);
                    cabaUbicado.comprbarSostenimiento(ubicacion);
                    inventario.cantSostenimientos++;
                }
                else
                {
                    print("COLOCADO2");
                    GameObject clone2 = Instantiate(sostenimiento, new Vector3(transform.position.x, 2.33f, 34.07f), transform.rotation) as GameObject;
                    clone2.SetActive(true);
                    Destroy(this.gameObject);
                     cabaUbicado.comprbarSostenimiento(ubicacion);
                    inventario.cantSostenimientos++;
                }


            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {

        if (other.tag == "Player")
        {
            print("Entre al sostenimiento");
            recogioSostenimiento = agarrarObjeto.cogioSostenimiento;
            if (recogioSostenimiento)
            {
                print("Colacr");
                canColocar = true;
            }

        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            recogioSostenimiento = agarrarObjeto.cogioSostenimiento;
            if (recogioSostenimiento)
            {
                print("salio");
                canColocar = false;
            }

        }
    }
}
