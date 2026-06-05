using UnityEngine;
using TMPro;

public class ColocarPuntalesVigasController : MonoBehaviour
{
    [Header("Zonas y Objetos")]
    [SerializeField] private GameObject[] zonasPuntalesVigas;
    [SerializeField] private GameObject[] objetosPuntalesVigas;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI mensajeUI;

    [Header("Misiones")]
    [SerializeField] private MisionManager misionManager;
    [SerializeField] private string misionPuntalesVigas;

    [Header("Flujo")]
    [SerializeField] private Bloque3Flow bloque3Flow;

    private bool tienePuntalViga = false;
    private int zonasCompletadas = 0;
    private int totalZonas;

    void Start()
    {
        DesactivarZonas(zonasPuntalesVigas);
        DesactivarObjetos(objetosPuntalesVigas);
        mensajeUI.text = "";
        totalZonas = zonasPuntalesVigas.Length;
    }

    void Update()
    {
        if (tienePuntalViga && Input.GetMouseButtonDown(0))
        {
            DetectarZonaColocacion("ZonaPuntalesVigas");
        }
    }

    public void RecogerPuntalViga()
    {
        tienePuntalViga = true;
        mensajeUI.text = "Lleva el puntal a las zonas marcadas";
        ActivarZonas(zonasPuntalesVigas);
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

                 indiceZona = System.Array.IndexOf(zonasPuntalesVigas, hit.collider.gameObject);

                hit.collider.gameObject.SetActive(false); // Desactiva la zona específica

                if (tagZona== "ZonaPuntalesVigas")
                {
                    zonasCompletadas++;
                    if (indiceZona >= 0 && indiceZona < objetosPuntalesVigas.Length)
                    {
                        objetosPuntalesVigas[indiceZona].SetActive(true);
                    }
                    

                    //mensajeUI.text = $"Puntal colocado. Restantes: {zonasPuntalesVigas.Length - zonasCompletadas}";
                    UnityEngine.Debug.Log($"Puntal colocado en: {hit.collider.name}. Restantes: {zonasPuntalesVigas.Length - zonasCompletadas}");

                    misionManager.ActualizarProgresoMision(misionPuntalesVigas, 1);

                    // Verifica si todas las zonas están completadas
                    if (zonasCompletadas == totalZonas)
                    {
                        UnityEngine.Debug.Log($"Misión '{misionPuntalesVigas}' completada.");
                        mensajeUI.text = "¡Puntales de vigas completados! Procede a la siguiente etapa.";
                        tienePuntalViga = false;
                        //DesactivarZonas(zonasPuntalesVigas);
                        bloque3Flow.CompletarPuntalesVigas();
                    }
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
