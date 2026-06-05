using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class colocarSostenimientos : MonoBehaviour
{

    [SerializeField]
    private GameObject sostenimientos1, sostenimientos2;
    public interaccionNPC interaccion;
    // Start is called before the first frame update
    void Start()
    {
        sostenimientos1.SetActive(false);
        sostenimientos2.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (interaccion.mSosenimiento)
        {
            sostenimientos1.SetActive(true);
            sostenimientos2.SetActive(true);
        }
    }
}
