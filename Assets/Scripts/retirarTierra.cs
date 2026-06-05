using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class retirarTierra : MonoBehaviour
{
    public bool canRetirar;
    [SerializeField]
    private GameObject tierraDestruir;
    void Start()
    {
        canRetirar = false;
        
    }

    // Update is called once per frame
    void Update()
    {
        if (canRetirar == true)
        {
            if (Input.GetMouseButton(0))
            {
                Destroy(this.gameObject);
                tierraDestruir.SetActive(false);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.name.ToString() == "Excavadora")
        {
            canRetirar = true;
        }
    }


    private void OnTriggerExit(Collider other)
    {
        if (other.name.ToString() == "Excavadora")
        {
            canRetirar = false;
        }
    }
}
