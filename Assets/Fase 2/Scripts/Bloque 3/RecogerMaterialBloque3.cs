using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Diagnostics;


public class RecogerMaterialBloque3 : MonoBehaviour
{
    [Header("Controlador de Materiales")]
    //[SerializeField] private ColocarMaterialesControllerBloque3 materialesController;
    [SerializeField] private ColocarPuntalesVigasController materialesController1;
    [SerializeField] private ColocarEstructuraVigasController materialesController2;
    [SerializeField] private ColocarTablerosVigasController materialesController3;
    [SerializeField] private ColocarPuntalesLosaController materialesController4;

    [Header("Configuración del Material")]
    [SerializeField] private string tipoMaterial; // "puntalesVigas", "estructuraVigas", "tablerosVigas", "puntalesLosa", "tablerosLosa"

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI mensajeUI; // Mensajes al usuario
    [SerializeField] private GameObject panelE;

    //
    [SerializeField] private InventarioVisual inventarioVisual; // Referencia al InventarioVisual
    [SerializeField] private string idMaterial; // ID del material (coincide con el array en InventarioVisual)
    //

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //mensajeUI.text = $"Presiona 'R' para recoger {ObtenerDescripcionMaterial(tipoMaterial)}.";

            if (Input.GetKeyDown(KeyCode.R))
            {
                // Llama al método correspondiente según el tipo de material
                switch (tipoMaterial)
                {
                    case "puntalesVigas":
                        materialesController1.RecogerPuntalViga();
                        inventarioVisual.ActualizarInventario(idMaterial);
                        UnityEngine.Debug.Log("aqui que hay");
                        break;
                    case "estructuraVigas":
                        materialesController2.RecogerEstructuraViga();
                        inventarioVisual.ActualizarInventario(idMaterial);
                        break;
                    case "tablerosVigas":
                        materialesController3.RecogerTableroViga();
                        inventarioVisual.ActualizarInventario(idMaterial);
                        break;
                    case "puntalesLosa":
                        materialesController4.RecogerPuntalLosa();
                        inventarioVisual.ActualizarInventario(idMaterial);
                        break;
                    case "tablerosLosa":
                        //materialesController.RecogerTablerosLosa();
                        break;
                    default:
                        UnityEngine.Debug.LogError($"Tipo de material no reconocido: {tipoMaterial}");
                        break;
                }

                mensajeUI.text = $"{ObtenerDescripcionMaterial(tipoMaterial)} recogido. Dirígete a las zonas marcadas.";
                gameObject.SetActive(false); // Desactiva el objeto de recogida
                panelE.SetActive(false);
            }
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

    private string ObtenerDescripcionMaterial(string tipo)
    {
        return tipo switch
        {
            "puntalesVigas" => "los puntales para las vigas",
            "estructuraVigas" => "la estructura de hierro para las vigas",
            "tablerosVigas" => "los tableros para las vigas",
            "puntalesLosa" => "los puntales para la losa",
            "tablerosLosa" => "los tableros para la losa",
            _ => "el material",
        };
    }
}