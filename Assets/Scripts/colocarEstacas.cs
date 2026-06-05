using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class colocarEstacas : MonoBehaviour
{
    [SerializeField]
    private GameObject estacaPrefab;
    [SerializeField]
    private bool recogioEstaca;
    [SerializeField]
    private AgarrarObjeto agarrarObjeto;
    [SerializeField]
    private int ubicacion;
    [SerializeField]
    private bool canColocar;
    [SerializeField]
    private inventario inventario;
    private bool estaca1, estaca2, estacas;
    // Start is called before the first frame update
    void Start()
    {
        recogioEstaca = false;

    }

    // Update is called once per frame
    void Update()
    {
        if (canColocar)
        {

            if (Input.GetMouseButton(0))
            {
                print("Estaca colocada");
                Instantiate(estacaPrefab, new Vector3(transform.position.x, 6.36f, transform.position.z), transform.rotation);
                Destroy(this.gameObject);
                comprobarNiveles(ubicacion);
                inventario.cantEstacas++;
                print("Estaca colocada exitosamente");
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.tag == "Player")
        {
            estacas = true;
            recogioEstaca = agarrarObjeto.cogioEstaca;
            if (recogioEstaca)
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
            estacas = false;
            recogioEstaca = agarrarObjeto.cogioEstaca;
            if (recogioEstaca)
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
                estaca1 = true;
                print("estaca 1");
                break;
            case 2:
                estaca2 = true;
                print("estaca 2");
                break;

        }
    }
}
