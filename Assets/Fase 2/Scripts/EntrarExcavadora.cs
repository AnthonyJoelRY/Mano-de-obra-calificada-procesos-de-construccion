using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EntrarExcavadora : MonoBehaviour
{
    [SerializeField] private GameObject panelE;
    [SerializeField] private TextMeshProUGUI mensajeUI;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            panelE.SetActive(true);
            mensajeUI.text = "'F' para subir al vehículo";
        }
    }

    private void OnTriggerExit(Collider other)
    {
        mensajeUI.text = "";
        panelE.SetActive(false);

    }
}
