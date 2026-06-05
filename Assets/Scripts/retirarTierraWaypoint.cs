using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class retirarTierraWaypoint : MonoBehaviour
{
    [SerializeField]
    private interaccionNPC interaccion;
    [SerializeField]
    private GameObject tierraRetirada;
    [SerializeField]
    private GameObject tierraWaypoint;
    void Start()
    {
        tierraRetirada.SetActive(true);
        tierraWaypoint.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (interaccion.mExcavar == true)
        {
            tierraWaypoint.SetActive(true);
        }
    }
}
