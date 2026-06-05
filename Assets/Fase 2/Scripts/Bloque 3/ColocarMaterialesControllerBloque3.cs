using UnityEngine;
using TMPro;

public class ColocarMaterialesControllerBloque3 : MonoBehaviour
{
    [Header("Zonas y Objetos para Vigas")]
    [SerializeField] private GameObject[] zonasPuntalesVigas;
    [SerializeField] private GameObject[] objetosPuntalesVigas;
    [SerializeField] private GameObject[] zonasEstructuraVigas;
    [SerializeField] private GameObject[] objetosEstructuraVigas;
    [SerializeField] private GameObject[] zonasTablerosVigas;
    [SerializeField] private GameObject[] objetosTablerosVigas;

    [Header("Zonas y Objetos para Losa")]
    [SerializeField] private GameObject[] zonasPuntalesLosa;
    [SerializeField] private GameObject[] objetosPuntalesLosa;
    [SerializeField] private GameObject[] zonasTablerosLosa;
    [SerializeField] private GameObject[] objetosTablerosLosa;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI mensajeUI; // Mensajes al usuario

    [Header("Flujo del Bloque")]
    [SerializeField] private Bloque3Flow bloque3Flow;
    
    
    [Header("MISIONES")]
    [SerializeField] private MisionManager misionManager; // Referencia al MisionManager
    [SerializeField] private string misionPuntalesVigas = "Colocar Puntales Vigas";
    [SerializeField] private string misionEstructuraVigas = "Colocar Estructura Vigas";
    [SerializeField] private string misionTablerosVigas = "Colocar Tableros Vigas";
    [SerializeField] private string misionPuntalesLosa = "Colocar Puntales Losa";
    [SerializeField] private string misionTablerosLosa = "Colocar Tableros Losa";

    private bool colocandoPuntalesVigas = false;
    private bool colocandoEstructuraVigas = false;
    private bool colocandoTablerosVigas = false;
    private bool colocandoPuntalesLosa = false;
    private bool colocandoTablerosLosa = false;

    private int zonasPuntalesVigasCompletadas = 0;
    private int zonasEstructuraVigasCompletadas = 0;
    private int zonasTablerosVigasCompletadas = 0;
    private int zonasPuntalesLosaCompletadas = 0;
    private int zonasTablerosLosaCompletadas = 0;


    private bool tienePuntales = false;
    private bool tieneEstructura = false;
    private bool tieneTableros = false;

    void Start()
    {
        DesactivarZonasYObjetos();
        mensajeUI.text = "";
    }
    public void RecogerPuntalesVigas()
    {
        colocandoPuntalesVigas = true;
        UnityEngine.Debug.Log("aqui que hay" + colocandoEstructuraVigas);
        mensajeUI.text = "Dirígete a las zonas marcadas para colocar los puntales de las vigas.";
        ActivarZonas(zonasPuntalesVigas);
    }

    public void RecogerEstructuraVigas()
    {
        colocandoEstructuraVigas = true;
        mensajeUI.text = "Dirígete a las zonas marcadas para colocar la estructura de hierro de las vigas.";
        ActivarZonas(zonasEstructuraVigas);
    }

    public void RecogerTablerosVigas()
    {
        colocandoTablerosVigas = true;
        mensajeUI.text = "Dirígete a las zonas marcadas para colocar los tableros de las vigas.";
        ActivarZonas(zonasTablerosVigas);
    }

    public void RecogerPuntalesLosa()
    {
        colocandoPuntalesLosa = true;
        mensajeUI.text = "Dirígete a las zonas marcadas para colocar los puntales de la losa.";
        ActivarZonas(zonasPuntalesLosa);
    }

    public void RecogerTablerosLosa()
    {
        colocandoTablerosLosa = true;
        mensajeUI.text = "Dirígete a las zonas marcadas para colocar los tableros de la losa.";
        ActivarZonas(zonasTablerosLosa);
    }

    private void ActivarZonas(GameObject[] zonas)
    {
        foreach (var zona in zonas) zona.SetActive(true);
    }
    private void DesactivarZonasYObjetos()
    {
        // Desactivar zonas y objetos al inicio
        foreach (var zona in zonasPuntalesVigas) zona.SetActive(false);
        foreach (var objeto in objetosPuntalesVigas) objeto.SetActive(false);
        foreach (var zona in zonasEstructuraVigas) zona.SetActive(false);
        foreach (var objeto in objetosEstructuraVigas) objeto.SetActive(false);
        foreach (var zona in zonasTablerosVigas) zona.SetActive(false);
        foreach (var objeto in objetosTablerosVigas) objeto.SetActive(false);
        foreach (var zona in zonasPuntalesLosa) zona.SetActive(false);
        foreach (var objeto in objetosPuntalesLosa) objeto.SetActive(false);
        foreach (var zona in zonasTablerosLosa) zona.SetActive(false);
        foreach (var objeto in objetosTablerosLosa) objeto.SetActive(false);
    }

    public void IniciarPuntalesVigas()
    {
        colocandoPuntalesVigas = true;
        mensajeUI.text = "Coloca los puntales en las zonas marcadas.";
        foreach (var zona in zonasPuntalesVigas) zona.SetActive(true);
    }

    public void IniciarEstructuraVigas()
    {
        colocandoEstructuraVigas = true;
        mensajeUI.text = "Coloca la estructura de hierro en las zonas marcadas.";
        foreach (var zona in zonasEstructuraVigas) zona.SetActive(true);
    }

    public void IniciarTablerosVigas()
    {
        colocandoTablerosVigas = true;
        mensajeUI.text = "Coloca los tableros en las zonas marcadas.";
        foreach (var zona in zonasTablerosVigas) zona.SetActive(true);
    }

    public void IniciarPuntalesLosa()
    {
        colocandoPuntalesLosa = true;
        mensajeUI.text = "Coloca los puntales en las zonas marcadas.";
        foreach (var zona in zonasPuntalesLosa) zona.SetActive(true);
    }

    public void IniciarTablerosLosa()
    {
        colocandoTablerosLosa = true;
        mensajeUI.text = "Coloca los tableros en las zonas marcadas.";
        foreach (var zona in zonasTablerosLosa) zona.SetActive(true);
    }

    void Update()
    {
        if (colocandoPuntalesVigas && Input.GetMouseButtonDown(0)) DetectarZona("ZonaPuntalesVigas", objetosPuntalesVigas, ref zonasPuntalesVigasCompletadas, () => bloque3Flow.CompletarPuntalesVigas());
        if (colocandoEstructuraVigas && Input.GetMouseButtonDown(0)) DetectarZona("ZonaEstructuraVigas", objetosEstructuraVigas, ref zonasEstructuraVigasCompletadas, () => bloque3Flow.CompletarEstructuraVigas());
        if (colocandoTablerosVigas && Input.GetMouseButtonDown(0)) DetectarZona("ZonaTablerosVigas", objetosTablerosVigas, ref zonasTablerosVigasCompletadas, () => bloque3Flow.CompletarTablerosVigas());
        if (colocandoPuntalesLosa && Input.GetMouseButtonDown(0)) DetectarZona("ZonaPuntalesLosa", objetosPuntalesLosa, ref zonasPuntalesLosaCompletadas, () => bloque3Flow.CompletarPuntalesLosa());
        if (colocandoTablerosLosa && Input.GetMouseButtonDown(0)) DetectarZona("ZonaTablerosLosa", objetosTablerosLosa, ref zonasTablerosLosaCompletadas, () => bloque3Flow.CompletarTablerosLosa());
    }

    private void DetectarZona(string tagZona, GameObject[] objetos, ref int zonasCompletadas, System.Action onCompletar)
    {
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f))
        {
            if (hit.collider.CompareTag(tagZona))
            {
                int indiceZona = System.Array.IndexOf(tagZona.Contains("Vigas") ? zonasPuntalesVigas : zonasPuntalesLosa, hit.collider.gameObject);
                hit.collider.gameObject.SetActive(false);
                zonasCompletadas++;

                if (indiceZona >= 0 && indiceZona < objetos.Length)
                {
                    objetos[indiceZona].SetActive(true);
                }

                string misionNombre = tagZona switch
                {
                    "ZonaPuntalesVigas" => misionPuntalesVigas,
                    "ZonaEstructuraVigas" => misionEstructuraVigas,
                    "ZonaTablerosVigas" => misionTablerosVigas,
                    "ZonaPuntalesLosa" => misionPuntalesLosa,
                    "ZonaTablerosLosa" => misionTablerosLosa,
                    _ => null
                };

                // Actualiza el progreso de la misión
                if (misionNombre != null)
                {
                    misionManager.ActualizarProgresoMision(misionNombre, 1);
                }

                mensajeUI.text = $"Zona completada. Restantes: {objetos.Length - zonasCompletadas}";

                if (zonasCompletadas == objetos.Length)
                {
                    onCompletar.Invoke();
                }
            }
        }
    }
}
