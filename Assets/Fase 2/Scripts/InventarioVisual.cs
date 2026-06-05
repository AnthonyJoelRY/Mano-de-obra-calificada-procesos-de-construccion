using UnityEngine;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;
using TMPro;

[System.Serializable]
public class MaterialVisual
{
    public string id; // Identificador único del material (ejemplo: "estructura", "mezcla")
    public Sprite icono; // Icono del material
    public string nombre; // Nombre del material
}

public class InventarioVisual : MonoBehaviour
{
    [Header("UI Elementos")]
    [SerializeField] private UnityEngine.UI.Image iconoObjeto; // Imagen en la UI para mostrar el material
    [SerializeField] private TextMeshProUGUI nombreObjeto; // Texto que muestra el nombre del material

    [Header("Materiales Disponibles")]
    [SerializeField] private MaterialVisual[] materiales;

    [Header("Configurable")]
    [SerializeField] private Sprite iconoPorDefecto; // Icono que se muestra cuando no hay material
    [SerializeField] private string textoPorDefecto = "Sin material";

    private MaterialVisual materialActual;

    // Método para actualizar el inventario con base en el identificador
    public void ActualizarInventario(string idMaterial)
    {
        materialActual = System.Array.Find(materiales, material => material.id == idMaterial);

        if (materialActual != null)
        {
            iconoObjeto.sprite = materialActual.icono;
            iconoObjeto.color = Color.white;
            nombreObjeto.text = materialActual.nombre;
        }
        else
        {
            LimpiarInventario();
        }
    }

    // Método para limpiar el inventario visual
    public void LimpiarInventario()
    {
        iconoObjeto.sprite = iconoPorDefecto;
        iconoObjeto.color = Color.gray;
        nombreObjeto.text = textoPorDefecto;
    }
}
