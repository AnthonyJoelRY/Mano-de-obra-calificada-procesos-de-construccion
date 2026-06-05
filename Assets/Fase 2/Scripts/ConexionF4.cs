using System.Collections;
using System.Collections.Generic;
using System.Runtime.Remoting.Messaging;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ConexionF4 : MonoBehaviour
{
    //[Header("Sistemas Iniciales")]
    //[SerializeField]
    //private GameObject panelFases;

    //[SerializeField]
    //private GameObject escenaf4;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ChangeSceneF4() 
    {
        SceneManager.LoadScene("Fase 4 -Prueba 2");
    }
}
