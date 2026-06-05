using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class activarHerramienta : MonoBehaviour
{
    // Start is called before the first frame update
   public  List<GameObject> listaHerramientas = new List<GameObject>();

    bool hach,mach;
    public int valorObjeto;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            hach = true;
            mach = true;
        }
        if (hach)
        {
            
            Invoke("hachacionFalse", 0.3f);
        }
        else if (mach)
        {
           
            Invoke("macheteFalse", 0.2f);
        }


    }

    public void activaHerramientaSeleccionada(int index)
    {
        for (int i=0;i<=listaHerramientas.Count-1;i++)
        {
            listaHerramientas[i].SetActive(false);
            if (i == index)
            {
                listaHerramientas[index].SetActive(true);
                valorObjeto = index;
            }
        }
        
    }

    public void desactivaHerramientaSeleccionada(int index)
    {
        for (int i = 0; i <= listaHerramientas.Count - 1; i++)
        {
            listaHerramientas[i].SetActive(false);
            if (i == index)
            {
                listaHerramientas[index].SetActive(false);
            }
        }

    }

    void hachacionFalse()
    {
        hach = false;
      
    }
    void macheteFalse()
    {
        mach = false;
        
    }
}
