using UnityEngine;
using TMPro;

public class ColocarEstructuraVigasController : MonoBehaviour
{
    [Header("Zonas y Objetos")]
    [SerializeField] private GameObject[] zonasEstructuraVigas;
    [SerializeField] private GameObject[] objetosEstructuraVigas;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI mensajeUI;

    [Header("Misiones")]
    [SerializeField] private MisionManager misionManager;
    [SerializeField] private string misionEstructuraVigas;

    [Header("Flujo")]
    [SerializeField] private Bloque3Flow bloque3Flow;

    private bool tieneEstructuraViga = false;
    private int zonasCompletadas = 0;
    private int totalZonas;

    void Start()
    {
        DesactivarZonas(zonasEstructuraVigas);
        DesactivarObjetos(objetosEstructuraVigas);
        mensajeUI.text = "";
        totalZonas = zonasEstructuraVigas.Length;
    }

    void Update()
    {
        if (tieneEstructuraViga && Input.GetMouseButtonDown(0))
        {
            DetectarZonaColocacion("ZonaEstructuraVigas");
        }
    }

    public void RecogerEstructuraViga()
    {
        tieneEstructuraViga = true;
        mensajeUI.text = "Lleva la estructura a las zonas marcadas. Sube la escalera";
        ActivarZonas(zonasEstructuraVigas);
    }

    private void DetectarZonaColocacion(string tagZona)
    {
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 100f))
        {
            if (hit.collider.CompareTag(tagZona))
            {
                int indiceZona = System.Array.IndexOf(zonasEstructuraVigas, hit.collider.gameObject);
                hit.collider.gameObject.SetActive(false); // Desactiva la zona específica

                if (indiceZona >= 0 && indiceZona < objetosEstructuraVigas.Length)
                {
                    objetosEstructuraVigas[indiceZona].SetActive(true);
                }

                zonasCompletadas++;
                mensajeUI.text = $"Estructura colocada. Restantes: {zonasEstructuraVigas.Length - zonasCompletadas}";
                UnityEngine.Debug.Log($"Estructura colocada en: {hit.collider.name}. Restantes: {zonasEstructuraVigas.Length - zonasCompletadas}");

                misionManager.ActualizarProgresoMision(misionEstructuraVigas, 1);

                // Verifica si todas las zonas están completadas
                if (zonasCompletadas == totalZonas)
                {
                    UnityEngine.Debug.Log($"Misión '{misionEstructuraVigas}' completada.");
                    mensajeUI.text = "¡Estructuras de vigas completadas! Procede a la siguiente etapa.";
                    tieneEstructuraViga = false;
                    bloque3Flow.CompletarEstructuraVigas();
                }
            }
        }
    }

    private void ActivarZonas(GameObject[] zonas)
    {
        foreach (var zona in zonas)
        {
            zona.SetActive(true);
        }
    }

    private void DesactivarZonas(GameObject[] zonas)
    {
        foreach (var zona in zonas)
        {
            zona.SetActive(false);
        }
    }

    private void DesactivarObjetos(GameObject[] objetos)
    {
        foreach (var objeto in objetos)
        {
            objeto.SetActive(false);
        }
    }
}
