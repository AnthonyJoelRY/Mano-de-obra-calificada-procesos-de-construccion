using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class recogerTierra : MonoBehaviour
{
    [SerializeField]
    private GameObject tierraRecogida;
    public bool contactoWaypoint;
    public bool tierraColocadaExito;
    public bool contactoTierra;
    [SerializeField]
    private inventario inventario;
    // Start is called before the first frame update
    void Start()
    {
        tierraRecogida.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (contactoTierra == true)
        {
            if (Input.GetMouseButtonDown(0))
            {
                tierraRecogida.SetActive(true);
            }
        }

        if (inventario.cantTierra == 1)
        {
            tierraRecogida.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag=="Tierra")
        {
            contactoTierra = true;
        }
        if (other.tag == "WaypointTierra")
        {
            contactoWaypoint = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag != "Tierra")
        {
            contactoTierra = false;
        }
        if (other.tag != "WaypointTierra")
        {
            contactoWaypoint = false;
        }
    }
}
