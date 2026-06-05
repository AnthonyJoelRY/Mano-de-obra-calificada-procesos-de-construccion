using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class desactivarNiveles : MonoBehaviour
{
    [SerializeField]
    private GameObject nivelColocado;
    public interaccionNPC interaccion;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (interaccion.mExcavar == true)
        {
            nivelColocado.SetActive(false);
        }
    }
}
