using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class desactivarHerramienta : MonoBehaviour
{
    public bool desactivarI, desactivarII, desactivarIII, desactivarV, contacto;
    public inventario inventa;
    public AgarrarObjeto agarrarObj;

    /// <summary>
    /// Start is called on the frame when a script is enabled just before
    /// any of the Update methods is called the first time.
    /// </summary>
    void Start()
    {
        
    }
    // Update is called once per frame
    void Update()
    {

        if (!desactivarI)
        {
            if (inventa.cantidaArbustosCortados == 2 && inventa.cantidadArbolesCortados == 2 && inventa.cantidadEscombrosQuitados == 6
                && inventa.cantidadEscombrosRecogidos == 5)
            {
                agarrarObj.activarHerramientas.desactivaHerramientaSeleccionada(0);
                agarrarObj.activarHerramientas.desactivaHerramientaSeleccionada(1);
                agarrarObj.activarHerramientas.desactivaHerramientaSeleccionada(2);
                agarrarObj.activarHerramientas.desactivaHerramientaSeleccionada(3);
                agarrarObj.activarHerramientas.desactivaHerramientaSeleccionada(4);
                agarrarObj.activarHerramientas.desactivaHerramientaSeleccionada(10);
                agarrarObj.textoMision.text = ("Ninguna");
                agarrarObj.UIImagen.sprite = Resources.Load<Sprite>("Sprites/None");
                desactivarI = true;
            }
        }

        if (!desactivarII)
        {
            if (inventa.cantEstacas == 2 && inventa.cantTierra == 1 && inventa.cantNivel == 2)
            {
                desactivarII = true;
                agarrarObj.activarHerramientas.desactivaHerramientaSeleccionada(6);
                agarrarObj.activarHerramientas.desactivaHerramientaSeleccionada(7);
                agarrarObj.activarHerramientas.desactivaHerramientaSeleccionada(8);
                agarrarObj.textoMision.text = ("Ninguna");
                agarrarObj.UIImagen.sprite = Resources.Load<Sprite>("Sprites/None");

            }
        }

        if (!desactivarIII)
        {
            if (inventa.cantidadCaballetesColocados == 8)
            {
                desactivarIII = true;
                agarrarObj.activarHerramientas.desactivaHerramientaSeleccionada(5);
                agarrarObj.textoMision.text = ("Ninguna");
                agarrarObj.UIImagen.sprite = Resources.Load<Sprite>("Sprites/None");
            }
        }

        if (!desactivarV)
        {
            if (inventa.cantSostenimientos == 12)
            {
                desactivarV = true;
                agarrarObj.activarHerramientas.desactivaHerramientaSeleccionada(9);
                agarrarObj.textoMision.text = ("Ninguna");
                agarrarObj.UIImagen.sprite = Resources.Load<Sprite>("Sprites/None");
            }
        }

    }
}
