using UnityEngine;
using TMPro;

public class ColocarMaterialesControllerBloque2 : MonoBehaviour
{
    [Header("Zonas y Objetos")]
    [SerializeField] private GameObject[] zonasTableros; // Zonas para colocar los tableros
    [SerializeField] private GameObject[] objetosTableros; // Tableros que se activan
    [SerializeField] private GameObject[] zonasPuntales; // Zonas para colocar los puntales
    [SerializeField] private GameObject[] objetosPuntales; // Puntales que se activan

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI mensajeUI; // Mensajes para el usuario

    [Header("Flujo")]
    [SerializeField] private Bloque2Flow bloque2Flow; // Referencia al flujo del bloque 2

    private bool tieneTablero = false; // Si el usuario recogió un tablero
    private bool tienePuntal = false; // Si el usuario recogió un puntal
    private int zonasTablerosCompletadas = 0; // Progreso en zonas de tableros
    private int zonasPuntalesCompletadas = 0; // Progreso en zonas de puntales


    [SerializeField] private MisionManager misionManager; // Referencia al MisionManager
    [SerializeField] private string misionTableros = "Colocacion de tableros";
    [SerializeField] private string misionPuntales = "Colocacion de Puntales";
    private int zonasColocadas = 0;
    private int totalZonas;

    void Start()
    {
        // Desactivar zonas y objetos al inicio
        DesactivarZonas(zonasTableros);
        DesactivarZonas(zonasPuntales);
        DesactivarObjetos(objetosTableros);
        DesactivarObjetos(objetosPuntales);

        mensajeUI.text = ""; // Limpia mensajes iniciales
        totalZonas= zonasTableros.Length;
    }

    void Update()
    {
        // Detectar interacción para colocar tableros
        if (tieneTablero && Input.GetMouseButtonDown(0))
        {
            DetectarZonaColocacion("ZonaTablero");
        }

        // Detectar interacción para colocar puntales
        if (tienePuntal && Input.GetMouseButtonDown(0))
        {
            DetectarZonaColocacion("ZonaPuntal");
        }
    }

    public void RecogerTablero()
    {
        tieneTablero = true;
        mensajeUI.text = "Lleva el tablero a las zonas marcadas.";
        ActivarZonas(zonasTableros);
    }

    public void RecogerPuntal()
    {
        tienePuntal = true;
        mensajeUI.text = "Lleva el puntal a las zonas marcadas.";
        ActivarZonas(zonasPuntales);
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

                if (tagZona == "ZonaTablero")
                {
                    indiceZona = System.Array.IndexOf(zonasTableros, hit.collider.gameObject);
                    zonasTablerosCompletadas++;
                    //mensajeUI.text = $"Tablero colocado. Restantes: {zonasTableros.Length - zonasTablerosCompletadas}";

                    if (indiceZona >= 0 && indiceZona < objetosTableros.Length)
                    {
                        objetosTableros[indiceZona].SetActive(true);
                    }
                    zonasColocadas++;
                    misionManager.ActualizarProgresoMision("Colocacion de tableros", 1);

                    if (zonasColocadas >= totalZonas)
                    {
                        UnityEngine.Debug.Log($"Misión '{misionTableros}' completada.");
                    }
                    if (zonasTablerosCompletadas == zonasTableros.Length)
                    {
                        mensajeUI.text = "Todos los tableros colocados. Realiza la mezcla.";
                        tieneTablero = false;
                        DesactivarZonas(zonasTableros);
                        bloque2Flow.CompletarTableros();
                    }
                }
                else if (tagZona == "ZonaPuntal")
                {
                    indiceZona = System.Array.IndexOf(zonasPuntales, hit.collider.gameObject);
                    zonasPuntalesCompletadas++;
                    mensajeUI.text = $"Puntal colocado. Restantes: {zonasPuntales.Length - zonasPuntalesCompletadas}";

                    if (indiceZona >= 0 && indiceZona < objetosPuntales.Length)
                    {
                        objetosPuntales[indiceZona].SetActive(true);
                    }
                    //misionManager.ActualizarProgresoMision(misionPuntales, 1);

                    if (zonasPuntalesCompletadas == zonasPuntales.Length)
                    {
                        mensajeUI.text = "Todos los puntales colocados. Procede a la siguiente etapa.";
                        tienePuntal = false;
                        DesactivarZonas(zonasPuntales);
                        bloque2Flow.CompletarPuntales();
                    }
                }

                hit.collider.gameObject.SetActive(false); // Desactiva la zona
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
