using UnityEngine;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

public class GaleriaPlanos : MonoBehaviour
{
    [SerializeField] private Sprite[] imagenesPlanos; // Array de imágenes del plano
    [SerializeField] private UnityEngine.UI.Image imagePlano; // Componente Image para mostrar las imágenes
    [SerializeField] private GameObject gO; // Componente Image para mostrar las imágenes
    [SerializeField] private Button btnAtras; // Botón para ir atrás
    [SerializeField] private Button btnSiguiente; // Botón para ir adelante
    [SerializeField] private Button btnCerrar; // Botón para cerrar el panel
    [SerializeField] private StopGame fase4Manager; // Botón para cerrar el panel
    [SerializeField] private GameObject panelSimulacion; // Panel de simulación
    [SerializeField] private GameObject botonPlanos; // Panel de simulación

    private int indiceActual = 0;
    private bool panelAbierto = false;

    void Start()
    {
        ActualizarPlano();

        // Asignar eventos a los botones
        btnAtras.onClick.AddListener(IrAtras);
        btnSiguiente.onClick.AddListener(IrAdelante);
        btnCerrar.onClick.AddListener(CerrarPanel);
    }

    void Update()
    {
        // Abrir/Cerrar panel con la tecla P
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (panelAbierto)
            {
                if (NPCBloqueController.miVariableGlobal)
                {
                    CerrarPanel();
                }
                else
                {
                    CerrarPanel();
                }
            }
            else
            {
                if (NPCBloqueController.miVariableGlobal)
                {
                    MostrarPanel();
                }
                else
                {
                    MostrarPanel();
                }
            }
        }

        // Solo procesar las flechas si el panel está abierto
        if (panelAbierto)
        {
            // Navegar con flechas izquierda/derecha
            if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
            {
                IrAdelante();
            }
            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
            {
                IrAtras();
            }
        }
    }

    private void IrAdelante()
    {
        if (indiceActual < imagenesPlanos.Length - 1)
        {
            indiceActual++;
            ActualizarPlano();
        }
    }

    private void IrAtras()
    {
        if (indiceActual > 0)
        {
            indiceActual--;
            ActualizarPlano();
        }
    }

    private void ActualizarPlano()
    {
        // Cambiar la imagen actual
        imagePlano.sprite = imagenesPlanos[indiceActual];

        // Configurar visibilidad de los botones
        btnAtras.gameObject.SetActive(indiceActual > 0);
        btnSiguiente.gameObject.SetActive(indiceActual < imagenesPlanos.Length - 1);
    }

    private void CerrarPanel()
    {
        if (NPCBloqueController.miVariableGlobal)
        {
            gO.SetActive(false); // Ocultar el panel
            panelAbierto = false; 
            //NPCBloqueController.miVariableGlobal=false;
        }
        else
        {
            panelSimulacion.gameObject.SetActive(true);
            botonPlanos.gameObject.SetActive(true);
            gO.SetActive(false); // Ocultar el panel
            fase4Manager.pararJuego(false, 1);
            //Time.timeScale = 1f; // Reanudar el juego (si fue pausado)
            panelAbierto = false;
        }
        

    }

    public void MostrarPanel()
    {
        if (NPCBloqueController.miVariableGlobal) {
            gO.SetActive(true); // Mostrar el panel
            panelAbierto = true;
            ActualizarPlano();
            
        }
        else
        {
            panelSimulacion.gameObject.SetActive(false);
            botonPlanos.gameObject.SetActive(false);
            gO.SetActive(true); // Mostrar el panel
            fase4Manager.pararJuego(true, 0);
            //Time.timeScale = 0f; // Pausar el juego (opcional)
            panelAbierto = true;
            ActualizarPlano(); // Asegurarse de que la primera imagen esté visible
        }

    }
}
