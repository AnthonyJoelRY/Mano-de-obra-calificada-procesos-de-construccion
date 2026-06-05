using System.Diagnostics;
using UnityEngine;

public class PuntoExcavacionFase4 : MonoBehaviour
{
    [SerializeField] private Fase4RetroexcavadoraManager manager;
    [SerializeField] public GameObject planoCubridor; // Plano que cubre el agujero

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Retroexcavadora"))
        {
            UnityEngine.Debug.Log("Excavación completada en: " + name);

            // Desactiva el plano cubridor
            if (planoCubridor != null)
            {
                planoCubridor.SetActive(false);
            }

            // Notifica al manager
            //manager.CompletarExcavacion(gameObject);
        }
    }
}
