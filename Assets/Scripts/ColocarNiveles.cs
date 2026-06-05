using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColocarNiveles : MonoBehaviour
{
    [SerializeField]
    private GameObject nivel;
    [SerializeField]
    private bool recogioNivel;
    [SerializeField]
    private AgarrarObjeto agarrarObjeto;
    private bool canColocar;
    [SerializeField]
    private int ubicacion;
    [SerializeField]
    private inventario inventario;
    private bool nivel1, nivel2, nivel3;
    // Start is called before the first frame update
    void Start()
    {
        recogioNivel = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (canColocar)
        {
            if (Input.GetMouseButton(0))
            {
                print("COLOCADO");
                Instantiate(nivel, new Vector3(transform.position.x, 6.98f, transform.position.z), transform.rotation);
                Destroy(this.gameObject);
                comprobarNiveles(ubicacion);
                inventario.cantNivel++;
                print("nivel colocado exitosamente");
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.tag == "Player")
        {
            recogioNivel = agarrarObjeto.cogioNivel;
            if (recogioNivel)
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
            recogioNivel = agarrarObjeto.cogioNivel;
            if (recogioNivel)
            {
                print("salio");
                canColocar = false;
            }

        }
    }

    public void comprobarNiveles(int valor)
    {
        switch (valor)
        {
            case 1:
                nivel1 = true;
                print("nivel1");
                break;
            case 2:
                nivel2 = true;
                print("nivel2");
                break;
        }
    }
}
