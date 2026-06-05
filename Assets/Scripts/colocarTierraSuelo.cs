using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class colocarTierraSuelo : MonoBehaviour
{
    [SerializeField]
    private GameObject TierraColocar;
    [SerializeField]
    private bool recogioPala;
    [SerializeField]
    private AgarrarObjeto agarrarObjeto;
    [SerializeField]
    private int ubicacion;
    [SerializeField]
    private bool canColocar;
    [SerializeField]
    private inventario inventario;
    public bool tierra1;
    // Start is called before the first frame update
    void Start()
    {
        recogioPala = false;

    }

    // Update is called once per frame
    void Update()
    {
        if (canColocar)
        {

            if (Input.GetMouseButton(0))
            {
                print("Estaca colocada");
                TierraColocar.SetActive(true);
                Destroy(this.gameObject);
                comprobarNiveles(ubicacion);
                inventario.cantTierra++;
                print("Tierra colocada exitosamente");
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.tag == "Player")
        {
            recogioPala = agarrarObjeto.cogioPala;
            if (recogioPala)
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
            recogioPala = agarrarObjeto.cogioPala;
            if (recogioPala)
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
                tierra1 = true;
                print("tierra 1");
                break;
       
        }
    }
}
