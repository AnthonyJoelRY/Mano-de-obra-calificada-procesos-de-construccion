using System.Collections;
using System.Collections.Generic;
using System.Runtime.Remoting.Messaging;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class volverLogin : MonoBehaviour
{
    //[Header("Sistemas Iniciales")]
    //[SerializeField]
    //private GameObject panelFases;

    //[SerializeField]
    //private  escenaf4;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void Salir()
    {
        //SceneManager.LoadScene("Bienvenida");
        Debug.Log("Exit");
        Application.Quit();
    }
}
