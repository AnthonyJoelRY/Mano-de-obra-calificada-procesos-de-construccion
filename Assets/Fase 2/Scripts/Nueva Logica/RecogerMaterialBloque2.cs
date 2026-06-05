using UnityEngine;
using TMPro;
//



//
public class RecogerMaterialBloque2 : MonoBehaviour
{
    [SerializeField] private ColocarMaterialesControllerBloque2 materialesController;
    [SerializeField] private bool esTablero = true; // Determina si es tablero o puntal
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI mensajeUI; // Mensajes al usuario
    [SerializeField] private GameObject panelE;
    //
    [SerializeField] private InventarioVisual inventarioVisual; // Referencia al InventarioVisual
    [SerializeField] private string idMaterial; // ID del material (coincide con el array en InventarioVisual)
    //
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.R))
        {
            panelE.SetActive(false);

            if (esTablero)
            {
                materialesController.RecogerTablero();
                inventarioVisual.ActualizarInventario(idMaterial);
            }
            else
            {
                materialesController.RecogerPuntal();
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
