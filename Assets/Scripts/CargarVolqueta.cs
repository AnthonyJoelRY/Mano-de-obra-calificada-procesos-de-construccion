using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CargarVolqueta : MonoBehaviour
{
    private bool cargado;
    private bool cargadoArbol;
    public GameObject waypoint;

    // Start is called before the first frame update
    void Start()
    {
        waypoint.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Retro")
        {
            cargado = this.gameObject.GetComponent<carControllerVolqueta>().cargado;
            cargadoArbol = other.gameObject.GetComponent<carController>().arbolRecogido;
            if (other.gameObject.GetComponent<carController>().cargado && !cargado && !cargadoArbol)
            {
                this.gameObject.GetComponent<carControllerVolqueta>().basura.SetActive(true);
                this.gameObject.GetComponent<carControllerVolqueta>().cargado = true;
                if (this.gameObject.GetComponent<carControllerVolqueta>().cargado)
                {
                    waypoint.SetActive(true);

                }
                other.gameObject.GetComponent<carController>().basura.SetActive(false);
                other.gameObject.GetComponent<carController>().cargado = false;
            }
            else if (other.gameObject.GetComponent<carController>().cargado && !cargado && cargadoArbol)
            {
                this.gameObject.GetComponent<carControllerVolqueta>().basuraArbol.SetActive(true);
                this.gameObject.GetComponent<carControllerVolqueta>().cargado = true;
                if (this.gameObject.GetComponent<carControllerVolqueta>().cargado)
                {
                    waypoint.SetActive(true);

                }
                other.gameObject.GetComponent<carController>().basuraArbol.SetActive(false);
                other.gameObject.GetComponent<carController>().cargado = false;
                other.gameObject.GetComponent<carController>().arbolRecogido = false;
            }
        }

        
    }
}
