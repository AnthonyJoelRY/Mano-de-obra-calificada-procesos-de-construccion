using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class recogerEscombros : MonoBehaviour
{
    // Start is called before the first frame update
    public inventario inventario;

    public void sumarInventario()
    {
        inventario.cantidadEscombrosQuitados++;
        print("sumando");
    }
}
