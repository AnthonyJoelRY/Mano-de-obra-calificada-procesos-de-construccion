using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class RecogerMezclaFundicion : MonoBehaviour
{
    [SerializeField] private AplicarMezclaContrapisoController contrapisoController;
    [SerializeField] private TextMeshProUGUI mensajeUI; // Mensaje para el usuario
    [SerializeField] private GameObject panelE;



    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.R))
        {
            contrapisoController.RecogerMezcla();
            gameObject.SetActive(false); // Oculta el objeto de la mezcla
            panelE.SetActive(false);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        panelE.SetActive(true);
        mensajeUI.text = "'R' para recoger la carretilla";
        UnityEngine.Debug.Log($"Interacción con {gameObject.name}.");
    }
    
    private void OnTriggerEcit(Collider other)
    {
        panelE.SetActive(false);
        mensajeUI.text = "";

    }

}
