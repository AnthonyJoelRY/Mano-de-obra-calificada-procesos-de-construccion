using UnityEngine;
using TMPro;
using System.Diagnostics;

public class ColocarMaterialesController : MonoBehaviour
{
    [SerializeField] private GameObject[] zonasEstructura; // Zonas para colocar la estructura
    [SerializeField] private GameObject[] zonasEncofrado; // Zonas para colocar el encofrado
    [SerializeField] private TMPro.TextMeshProUGUI mensajeUI; // Mensajes para el usuario


    [SerializeField] private GameObject[] objetosEstructura;
    [SerializeField] private GameObject[] objetosEncofrado;
    [SerializeField] private Bloque1Flow bloque1Flow; 

    private bool tieneEstructura = false; // Indica si el usuario recogió la estructura
    private bool tieneEncofrado = false; // Indica si el usuario recogió el encofrado
    private int zonasEstructuraCompletadas = 0; // Zonas de estructura completadas
    private int zonasEncofradoCompletadas = 0; // Zonas de encofrado completadas

    [SerializeField] private MisionManager misionManager; // Referencia al MisionManager

    [SerializeField] private string misionEstructuraNombre = "Colocar Estructura";
    [SerializeField] private string misionEncofradoNombre = "Colocar Encofrado";

    
    [Header("Feedback")]
    [SerializeField] private ParticleSystem particulasExito; // Partículas que se reproducirán al colocar
    [SerializeField] private AudioClip sonidoExito; // Sonido que se reproducirá al colocar

    //
    [SerializeField] private GameObject npcMezcla; // NPC para la dosificación
    [SerializeField] private GameObject cadenazapata; // NPC para la dosificación
    //
    void Start()
    {
        // Asegúrate de que las zonas estén inactivas al inicio
        foreach (GameObject zona in zonasEstructura)
        {
            zona.SetActive(false);
        }
        foreach (GameObject zona in zonasEncofrado)
        {
            zona.SetActive(false);
        }
        // Desactivar objetos a seguir
        foreach (GameObject objeto in objetosEstructura)
        {
            objeto.SetActive(false);
        }
        foreach (GameObject objeto in objetosEncofrado)
        {
            objeto.SetActive(false);
        }
        mensajeUI.text = ""; // Limpia mensajes iniciales

        //Agregado al sistema de guardado
        //RestaurarProgreso();
        //Finalizado al sistema de guardado
    }

    private void RestaurarProgreso()
    {
        zonasEstructuraCompletadas = misionManager.ObtenerProgresoMision(misionEstructuraNombre);
        zonasEncofradoCompletadas = misionManager.ObtenerProgresoMision(misionEncofradoNombre);
        if(zonasEstructuraCompletadas > 0) {

            tieneEstructura = true;
            cadenazapata.SetActive(false);
            npcMezcla.SetActive(false);
            foreach (GameObject zona in zonasEstructura)
            {
                zona.SetActive(true);
            }
            foreach (GameObject objeto in objetosEstructura)
            {
                objeto.SetActive(false);
            }
        }

        if (zonasEncofradoCompletadas > 0)
        {
            foreach (GameObject zona in zonasEncofrado)
            {
                zona.SetActive(true);
            }
            
            tieneEncofrado = true;
            cadenazapata.SetActive(false);
            foreach (GameObject zona in objetosEncofrado)
            {
                zona.SetActive(true);
            }

        }
       
        for (int i = 0; i < zonasEstructuraCompletadas; i++)
        {
            if (i < zonasEstructura.Length && i < objetosEstructura.Length)
            {
                zonasEstructura[i].SetActive(false);
                objetosEstructura[i].SetActive(true);
                cadenazapata.SetActive(false);
            }
        }

        for (int i = 0; i < zonasEncofradoCompletadas; i++)
        {
            if (i < zonasEncofrado.Length && i < objetosEncofrado.Length)
            {
                zonasEncofrado[i].SetActive(false);
                objetosEncofrado[i].SetActive(true);
            }
        }

        if (zonasEstructuraCompletadas == zonasEstructura.Length)
        {
            mensajeUI.text = "Todas las zonas de estructura completadas. Procede a recoger el encofrado.";
            tieneEstructura = false; // Desactiva la estructura


            bloque1Flow.CompletarEstruturas();

        }
        if (zonasEncofradoCompletadas == zonasEncofrado.Length)
        {
            mensajeUI.text = "¡Todas las zonas completadas! Procede al siguiente paso.";
            FinalizarPaso();
        }

    }

    void Update()
    {
        if (tieneEstructura && Input.GetMouseButtonDown(0))
        {
            DetectarZonaColocacion("ZonaEstructura");
        }

        if (tieneEncofrado && Input.GetMouseButtonDown(0))
        {
            DetectarZonaColocacion("ZonaEncofrado");
        }
    }

    public void RecogerEstructura()
    {
        tieneEstructura = true;
        mensajeUI.text = "Lleva la estructura a las zonas marcadas.";
        foreach (GameObject zona in zonasEstructura)
        {
            zona.SetActive(true); // Activa las zonas de estructura
        }
    }

    public void RecogerEncofrado()
    {
        tieneEncofrado = true;
        mensajeUI.text = "Lleva el encofrado a las zonas marcadas.";
        foreach (GameObject zona in zonasEncofrado)
        {
            zona.SetActive(true); // Activa las zonas de encofrado
        }
    }

    private void DetectarZonaColocacion(string tagZona)
    {
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f))
        {
            if (hit.collider.CompareTag(tagZona))
            {
                UnityEngine.Debug.Log($"Material colocado en: {hit.collider.name}");
                int indiceZona = -1;
                if (tagZona == "ZonaEstructura")
                {
                    indiceZona = System.Array.IndexOf(zonasEstructura, hit.collider.gameObject);
                }
                else if (tagZona == "ZonaEncofrado")
                {
                    indiceZona = System.Array.IndexOf(zonasEncofrado, hit.collider.gameObject);
                }
                hit.collider.gameObject.SetActive(false); // Desactiva la zona

                ///////
                // Reproducir partículas de éxito
                
                if (particulasExito != null)
                {
                    particulasExito.transform.position = hit.point; // Coloca las partículas en el punto de colocación
                    particulasExito.Play(); // Reproduce las partículas
                }

                // Reproducir sonido de éxito
                if (sonidoExito != null)
                {
                    AudioSource.PlayClipAtPoint(sonidoExito, hit.point); // Reproduce el sonido en la posición del impacto
                }
                ///////

                if (tagZona == "ZonaEstructura")
                {
                    zonasEstructuraCompletadas++;

                    // Activa el objeto correspondiente a esta zona de estructura
                    if (indiceZona >= 0 && indiceZona < objetosEstructura.Length)
                    {
                        objetosEstructura[indiceZona].SetActive(true);
                    }

                    //mensajeUI.text = $"Zona de estructura completada. Restantes: {zonasEstructura.Length - zonasEstructuraCompletadas}";


                    misionManager.ActualizarProgresoMision(misionEstructuraNombre, 1);

                    if (zonasEstructuraCompletadas == zonasEstructura.Length)
                    {
                        mensajeUI.text = "Todas las zonas de estructura completadas. Procede a recoger el encofrado.";
                        tieneEstructura = false; // Desactiva la estructura

                        
                        bloque1Flow.CompletarEstruturas();

                    }
                }
                else if (tagZona == "ZonaEncofrado")
                {
                    zonasEncofradoCompletadas++;

                    // Activa el objeto correspondiente a esta zona de encofrado
                    if (indiceZona >= 0 && indiceZona < objetosEncofrado.Length)
                    {
                        objetosEncofrado[indiceZona].SetActive(true);
                    }

                    //mensajeUI.text = $"Zona de encofrado completada. Restantes: {zonasEncofrado.Length - zonasEncofradoCompletadas}";
                    misionManager.ActualizarProgresoMision(misionEncofradoNombre, 1);

                    if (zonasEncofradoCompletadas == zonasEncofrado.Length)
                    {
                        mensajeUI.text = "¡Todas las zonas completadas! Procede al siguiente paso.";
                        FinalizarPaso();
                    }
                }
            }
        }
    }

    private void FinalizarPaso()
    {
        UnityEngine.Debug.Log("Paso completado.");
        mensajeUI.text = ""; // Limpia mensajes
               
        bloque1Flow.CompletarEnconfrado();
    }
}
