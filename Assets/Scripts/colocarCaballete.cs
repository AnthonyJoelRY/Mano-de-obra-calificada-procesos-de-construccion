using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class colocarCaballete : MonoBehaviour
{
    [SerializeField]
    private GameObject caballete;
    [SerializeField]
    private bool recogioCaballete;
    [SerializeField]
    private AgarrarObjeto agarrarObjeto;
    private bool canColocar;
    [SerializeField]
    private int ubicacion;
    [SerializeField]
    private caballetesColocados cabaUbicado;
    [SerializeField]
    private inventario inventario;

    // Start is called before the first frame update
    void Start()
    {
        recogioCaballete = false;
        //Instantiate(caballete, new Vector3(transform.position.x,0.75f,transform.position.z), transform.rotation);
    }

    // Update is called once per frame
    void Update()
    {
        if (canColocar)
        {
            if (Input.GetMouseButton(0))
            {
                print("COLOCADO");
                Instantiate(caballete, new Vector3(transform.position.x, 8.96f, transform.position.z), transform.rotation);
                Destroy(this.gameObject);
                cabaUbicado.comprobarCaballet(ubicacion);
                inventario.cantidadCaballetesColocados++;
            }
        }
     
    }
    private void OnTriggerEnter(Collider other)
    {
        
        if (other.tag=="Player")
        {
            recogioCaballete = agarrarObjeto.cogioCaballete;
             if (recogioCaballete)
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
            recogioCaballete = agarrarObjeto.cogioCaballete;
             if (recogioCaballete)
              {
                print("salio");
                canColocar = false;
            }

        }
    }
}
