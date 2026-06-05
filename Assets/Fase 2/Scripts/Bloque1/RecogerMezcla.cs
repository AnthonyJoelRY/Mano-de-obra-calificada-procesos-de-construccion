using System.Diagnostics;
using UnityEngine;
using TMPro;

public class RecogerMezcla : MonoBehaviour
{
    [SerializeField] private AplicarMezclaController aplicarMezclaController;
    [SerializeField] private AplicarMezclaFundicionController aplicarMezclaFundiController;
    [SerializeField] private TextMeshProUGUI mensajeUI; // Mensaje para el usuario
    [SerializeField] private GameObject objetoFundicion;
    [SerializeField] private GameObject panelE;


    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.R))
        {
            aplicarMezclaController.RecogerMezcla();
            panelE.SetActive(false);
            if (gameObject == objetoFundicion)
            {
                aplicarMezclaFundiController.RecogerMezcla();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        panelE.SetActive(true);
        mensajeUI.text = "'R' para recoger la carretilla";
        UnityEngine.Debug.Log("Interacción con el pico.");
        if (gameObject == objetoFundicion)
        {
            mensajeUI.text = "'R' para recoger la carretilla";
        }

        UnityEngine.Debug.Log($"Interacción con {gameObject.name}.");
    }
    private void OnTriggerExit(Collider other)
    {
        panelE.SetActive(false);
        mensajeUI.text = "";

    }
}
