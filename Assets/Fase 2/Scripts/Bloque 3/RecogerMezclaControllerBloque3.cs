using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class RecogerMezclaControllerBloque3 : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI mensajeUI; // Mensajes para el usuario
    [SerializeField] private GameObject panelE;

    [Header("Controlador de Aplicación")]
    [SerializeField] private AplicarMezclaControllerBloque3 aplicarMezclaController; // Controlador de aplicación


   

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.R))
        {
            panelE.SetActive(false);
            //mensajeUI.text = "Manguera recogida. Aplica la mezcla en las zonas marcadas";
            mensajeUI.text = "";
            aplicarMezclaController.RecogerMezcla(); // Activa el siguiente paso
            gameObject.SetActive(true); // Desactiva el objeto de interacción
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            panelE.SetActive(false);

            mensajeUI.text = ""; // Limpia el mensaje al salir
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        panelE.SetActive(true);
        mensajeUI.text = "'R' para recoger la manguera"; // Mostrar instrucción

    }
}