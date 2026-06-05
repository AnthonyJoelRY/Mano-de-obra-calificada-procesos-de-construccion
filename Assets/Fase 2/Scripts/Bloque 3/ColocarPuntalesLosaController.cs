using UnityEngine;
using TMPro;

public class ColocarPuntalesLosaController : MonoBehaviour
{
    [Header("Zonas y Objetos")]
    [SerializeField] private GameObject[] zonasPuntalesLosa;
    [SerializeField] private GameObject[] objetosPuntalesLosa;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI mensajeUI;

    [Header("Misiones")]
    [SerializeField] private MisionManager misionManager;
    [SerializeField] private string misionPuntalesLosa;

    [Header("Flujo")]
    [SerializeField] private Bloque3Flow bloque3Flow;

    private bool tienePuntalLosa = false;
    private int zonasCompletadas = 0;
    private int totalZonas;

    void Start()
    {
        DesactivarZonas(zonasPuntalesLosa);
        DesactivarObjetos(objetosPuntalesLosa);
        mensajeUI.text = "";
        totalZonas = zonasPuntalesLosa.Length;
    }

    void Update()
    {
        if (tienePuntalLosa && Input.GetMouseButtonDown(0))
        {
            DetectarZonaColocacion("ZonaPuntalesLosa");
        }
    }

    public void RecogerPuntalLosa()
    {
        tienePuntalLosa = true;
        mensajeUI.text = "Lleva los puntales a las zonas marcadas. Sube la escalera";
        ActivarZonas(zonasPuntalesLosa);
    }

    private void DetectarZonaColocacion(string tagZona)
    {
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 100f))
        {
            if (hit.collider.CompareTag(tagZona))
            {
                int indiceZona = System.Array.IndexOf(zonasPuntalesLosa, hit.collider.gameObject);
                hit.collider.gameObject.SetActive(false); // Desactiva la zona específica

                if (indiceZona >= 0 && indiceZona < objetosPuntalesLosa.Length)
                {
                    objetosPuntalesLosa[indiceZona].SetActive(true);
                }

                zonasCompletadas++;
                mensajeUI.text = $"Puntal colocado. Restantes: {zonasPuntalesLosa.Length - zonasCompletadas}";
                UnityEngine.Debug.Log($"Puntal colocado en: {hit.collider.name}. Restantes: {zonasPuntalesLosa.Length - zonasCompletadas}");

                misionManager.ActualizarProgresoMision(misionPuntalesLosa, 1);

                // Verifica si todas las zonas están completadas
                if (zonasCompletadas == totalZonas)
                {
                    UnityEngine.Debug.Log($"Misión '{misionPuntalesLosa}' completada.");
                    mensajeUI.text = "¡Puntales de losa completados! Procede a la siguiente etapa";
                    tienePuntalLosa = false;
                    bloque3Flow.CompletarPuntalesLosa();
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
