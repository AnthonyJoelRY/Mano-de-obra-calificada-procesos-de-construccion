using System.Diagnostics;
using UnityEngine;
using TMPro;


public class InteractuarPico : MonoBehaviour
{
    [SerializeField] private PicoController picoController; // Referencia al controlador del pico
    [SerializeField] private TextMeshProUGUI mensajeUI; // Mensaje para el usuario
    [SerializeField] private GameObject pisozanjas; // Mensaje para el usuario


    [SerializeField] private InventarioVisual inventarioVisual; // Referencia al InventarioVisual
    [SerializeField] private string idMaterial; // ID del material (coincide con el array en InventarioVisual)

    private void OnTriggerEnter(Collider other)
    {
        //mensajeUI.text = "Presiona E para recoger el pico";
        UnityEngine.Debug.Log("Interacción con el pico.");



    }

    private void OnTriggerStay(Collider other)
    {
        if ( Bloque1Flow.picoActive && other.tag == "Player" && Input.GetMouseButtonDown(0))
        {
            UnityEngine.Debug.Log("Interacción con el pico.");
            picoController.RecogerPico();
            inventarioVisual.ActualizarInventario(idMaterial);
            gameObject.SetActive(false); // Desactiva el objeto del pico
            pisozanjas.SetActive(false);
        }
    }
}
