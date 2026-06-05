using UnityEngine;
using TMPro;

public class RecogerMaterial : MonoBehaviour
{
    [SerializeField] private ColocarMaterialesController materialesController;
    [SerializeField] private bool esEstructura = true; // Determina si es estructura o encofrado
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI mensajeUI; // Mensajes al usuario
    [SerializeField] private GameObject panelE;

    [SerializeField] private InventarioVisual inventarioVisual; // Referencia al InventarioVisual
    [SerializeField] private string idMaterial; // ID del material (coincide con el array en InventarioVisual)

    private void OnTriggerStay(Collider other)
    {
        //if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.R))
        if (other.tag == "Player" && Input.GetKeyDown(KeyCode.R))
        {
            panelE.SetActive(false);

            if (esEstructura)
            {
                materialesController.RecogerEstructura();
                inventarioVisual.ActualizarInventario(idMaterial);

            }
            else
            {
                materialesController.RecogerEncofrado();
                inventarioVisual.ActualizarInventario(idMaterial);

            }
            
            gameObject.SetActive(false); // Desactiva el objeto

        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            panelE.SetActive(false);
            mensajeUI.text = ""; // Limpia el mensaje al salir del Trigger
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            panelE.SetActive(true);
            mensajeUI.text = "'R' para recoger"; // Limpia el mensaje al salir del Trigger
            
        }
    }


}
