using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class RecogerMezclaTableroController : MonoBehaviour
{
    [SerializeField] private AplicarMezclaTableroController aplicarMezclaController; // Referencia al controlador de aplicación
    [SerializeField] private TextMeshProUGUI mensajeUI; // Mensajes para el usuario
    [SerializeField] private GameObject panelE;

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.R))
        {
            panelE.SetActive(false);
            mensajeUI.text = ""; // Limpia el mensaje
            aplicarMezclaController.RecogerMezcla(); // Notifica al controlador de aplicación
            gameObject.SetActive(true); // Desactiva el objeto de mezcla
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            panelE.SetActive(true);
            mensajeUI.text = "'R' para recoger la manguera"; // Mostrar instrucción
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
}