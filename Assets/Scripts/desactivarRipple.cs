using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class desactivarRipple : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (this.gameObject.tag == "escombrera")
        {
            if (other.gameObject.tag == "volqueta")
            {
                print("descargando");
                other.gameObject.GetComponent<carControllerVolqueta>().cargado = false;
                other.gameObject.GetComponent<carControllerVolqueta>().basura.SetActive(false);
                other.gameObject.GetComponent<carControllerVolqueta>().basuraArbol.SetActive(false);
                this.gameObject.SetActive(false);
                other.gameObject.GetComponent<carControllerVolqueta>().checkElimnado.SetActive(false);
            }
        }
        else
        {
            if (other.gameObject.tag == "Player")
            {
                this.gameObject.SetActive(false);
            }

        }

    }
}
