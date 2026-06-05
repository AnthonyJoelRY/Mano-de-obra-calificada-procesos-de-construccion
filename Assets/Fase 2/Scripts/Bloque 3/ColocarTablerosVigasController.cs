using UnityEngine;
using TMPro;

public class ColocarTablerosVigasController : MonoBehaviour
{
    [Header("Zonas y Objetos")]
    [SerializeField] private GameObject[] zonasTablerosVigas;
    [SerializeField] private GameObject[] objetosTablerosVigas;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI mensajeUI;

    [Header("Misiones")]
    [SerializeField] private MisionManager misionManager;
    [SerializeField] private string misionTablerosVigas;

    [Header("Flujo")]
    [SerializeField] private Bloque3Flow bloque3Flow;

    private bool tieneTableroViga = false;
    private int zonasCompletadas = 0;
    private int totalZonas;

    void Start()
    {
        DesactivarZonas(zonasTablerosVigas);
        DesactivarObjetos(objetosTablerosVigas);
        mensajeUI.text = "";
        totalZonas = zonasTablerosVigas.Length;
    }

    void Update()
    {
        if (tieneTableroViga && Input.GetMouseButtonDown(0))
        {
            DetectarZonaColocacion("ZonaTablerosVigas");
        }
    }

    public void RecogerTableroViga()
    {
        tieneTableroViga = true;
        mensajeUI.text = "Lleva el tablero a las zonas marcadas. Sube la escalera";
        ActivarZonas(zonasTablerosVigas);
    }

    private void DetectarZonaColocacion(string tagZona)
    {
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 100f))
        {
            if (hit.collider.CompareTag(tagZona))
            {
                int indiceZona = System.Array.IndexOf(zonasTablerosVigas, hit.collider.gameObject);
                hit.collider.gameObject.SetActive(false); // Desactiva la zona específica

                if (indiceZona >= 0 && indiceZona < objetosTablerosVigas.Length)
                {
                    objetosTablerosVigas[indiceZona].SetActive(true);
                }

                zonasCompletadas++;
                mensajeUI.text = $"Tablero colocado. Restantes: {zonasTablerosVigas.Length - zonasCompletadas}";
                UnityEngine.Debug.Log($"Tablero colocado en: {hit.collider.name}. Restantes: {zonasTablerosVigas.Length - zonasCompletadas}");

                misionManager.ActualizarProgresoMision(misionTablerosVigas, 1);

                // Verifica si todas las zonas están completadas
                if (zonasCompletadas == totalZonas)
                {
                    UnityEngine.Debug.Log($"Misión '{misionTablerosVigas}' completada.");
                    mensajeUI.text = "¡Tableros de vigas completados! Procede a la siguiente etapa.";
                    tieneTableroViga = false;
                    bloque3Flow.CompletarTablerosVigas();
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
