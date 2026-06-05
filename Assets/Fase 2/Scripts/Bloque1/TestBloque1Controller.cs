using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;

[Serializable]
public class Pregunta
{
    public string texto;
    [Tooltip("Debe tener exactamente 3 opciones")]
    public string[] opciones = new string[3];
    [Tooltip("0 para primera opción, 1 para segunda, 2 para tercera")]
    public int respuestaCorrecta;

    public Pregunta() {
        opciones = new string[3];
    }

}

public class TestBloque1Controller : MonoBehaviour
{
    [SerializeField] private GameObject panelTest;
    [SerializeField] private TextMeshProUGUI textoPregunta;
    [SerializeField] private Button botonOpcion1, botonOpcion2, botonOpcion3;
    [SerializeField] private TextMeshProUGUI textoResultado;
    [SerializeField] private Button botonFinalizar;
    [SerializeField] private Button botonRepetir;

    [SerializeField] private GameObject iconoTriste;
    [SerializeField] private GameObject iconoAlegre;

    [SerializeField] private NPCBloqueController bloquesController;

    [Header("Cámaras")]
    [SerializeField] private Camera camaraJugador;
    [SerializeField] private Camera camaraTest;

    [Header("Configuración de Preguntas por Bloque")]
    [Tooltip("Preguntas para el Bloque 1")]
    [SerializeField] private Pregunta[] preguntasBloque1;
    [Tooltip("Preguntas para el Bloque 2")]
    [SerializeField] private Pregunta[] preguntasBloque2;
    [Tooltip("Preguntas para el Bloque 3")]
    [SerializeField] private Pregunta[] preguntasBloque3;

    private List<Pregunta> preguntasSeleccionadas = new List<Pregunta>();
    private int preguntaActual = 0;
    private int puntaje = 0;
    private int bloqueActual = 1; // Por defecto comienza en bloque 1
    private float porcentajeAprobacion = 0;
    public bool excavacion;

    //........
    //private string[] puntajesTest = new string[11];
    public string ExcavacionesTerreno;
    public string Replantillo;
    public string ArmaduraAcero;
    public string TablerosEncofrado;
    public string HormigonSuelo;
    public string ColocacionTableros;
    public string HormigonColumnas;
    public string PuntalesVigasLosa;
    public string ArmaduraHierro;
    public string EncofradoVigas;
    public string HormigonVigasLosa;

    private string NombreReto;
    [SerializeField] private FireBaseControllerMisiones fireBaseControllerMisiones; // Firebase
    void Start()
    {
        //panelTest.SetActive(false);
        iconoTriste.SetActive(false);
        iconoAlegre.SetActive(false);
        textoResultado.text = "";
        botonFinalizar.gameObject.SetActive(false);
        botonRepetir.gameObject.SetActive(false);

        botonOpcion1.onClick.AddListener(() => EvaluarRespuesta(0));
        botonOpcion2.onClick.AddListener(() => EvaluarRespuesta(1));
        botonOpcion3.onClick.AddListener(() => EvaluarRespuesta(2));
    }

    public void SetBloque(int numeroBloque)
    {
        bloqueActual = numeroBloque;
        UnityEngine.Debug.Log($"Configurado para Bloque {bloqueActual}");
       

    }

    private Pregunta[] ObtenerPreguntasDelBloque()
    {
        switch (bloqueActual)
        {
            case 1:
                
                return preguntasBloque1;
            case 2:
                return preguntasBloque2;
            case 3:
                return preguntasBloque3;
            default:
                UnityEngine.Debug.LogError($"Bloque no válido: {bloqueActual}");
                return null;
        }
    }

    public void IniciarTest()
    {
        panelTest.SetActive(true);
        iconoTriste.SetActive(false);
        iconoAlegre.SetActive(false);
        
        botonRepetir.gameObject.SetActive(false);
        botonFinalizar.gameObject.SetActive(false);

        Pregunta[] preguntasDisponibles = ObtenerPreguntasDelBloque();

        if (preguntasDisponibles == null || preguntasDisponibles.Length < 5)
        {
            UnityEngine.Debug.LogError($"Debe haber al menos 5 preguntas disponibles para el bloque {bloqueActual}.");
            return;
        }

        
        preguntaActual = 0;
        puntaje = 0;
        porcentajeAprobacion = 0;

    preguntasSeleccionadas.Clear();

        // Seleccionar 5 preguntas aleatorias del bloque actual
        List<int> indicesDisponibles = Enumerable.Range(0, preguntasDisponibles.Length).ToList();
        for (int i = 0; i < 5; i++)
        {
            int indiceAleatorio = UnityEngine.Random.Range(0, indicesDisponibles.Count);
            preguntasSeleccionadas.Add(preguntasDisponibles[indicesDisponibles[indiceAleatorio]]);
            indicesDisponibles.RemoveAt(indiceAleatorio);
        }

        UnityEngine.Debug.Log($"Test iniciado para Bloque {bloqueActual}. Preguntas seleccionadas: {preguntasSeleccionadas.Count}");

        botonOpcion1.gameObject.SetActive(true);
        botonOpcion2.gameObject.SetActive(true);
        botonOpcion3.gameObject.SetActive(true);
        textoResultado.text = "";

        MostrarPregunta();
        GuardarProgresoTest();
    }

    private void MostrarPregunta()
    {
        if (preguntaActual < preguntasSeleccionadas.Count)
        {
            Pregunta pregunta = preguntasSeleccionadas[preguntaActual];
            textoPregunta.text = $"Bloque {bloqueActual} - Pregunta {preguntaActual + 1}/5:\n{pregunta.texto}";

            botonOpcion1.GetComponentInChildren<UnityEngine.UI.Text>().text = pregunta.opciones[0];
            botonOpcion2.GetComponentInChildren<UnityEngine.UI.Text>().text = pregunta.opciones[1];
            botonOpcion3.GetComponentInChildren<UnityEngine.UI.Text>().text = pregunta.opciones[2];
        }
        else
        {
            FinalizarTest();
        }
    }

    private void EvaluarRespuesta(int opcionSeleccionada)
    {
        Pregunta pregunta = preguntasSeleccionadas[preguntaActual];

        if (opcionSeleccionada == pregunta.respuestaCorrecta)
        {
            puntaje++;
        }

        preguntaActual++;
        MostrarPregunta();
    }

    private void FinalizarTest()
    {
        textoPregunta.text = "";
        botonOpcion1.gameObject.SetActive(false);
        botonOpcion2.gameObject.SetActive(false);
        botonOpcion3.gameObject.SetActive(false);

        porcentajeAprobacion = (float)puntaje / preguntasSeleccionadas.Count * 100;

        if(porcentajeAprobacion == 100)
        {
            
            textoResultado.text = $"Perfecto ¡Has aprobado el test del Bloque {bloqueActual}!\nPuntaje: {puntaje}/5 ({porcentajeAprobacion:F1}%)";
            botonFinalizar.gameObject.SetActive(true);
            iconoAlegre.SetActive(true);
            iconoTriste.SetActive(false);
            
            botonRepetir.gameObject.SetActive(false);
            ActualizarProgresoTest();


        }

        /*else if(porcentajeAprobacion == 80)
        {
            textoResultado.text = $"Muy bien ¡Has obtenido un buen puntaje del Bloque {bloqueActual}!. Si quieres mejorar tu puntaje intenta de nuevo o finaliza.\nPuntaje: {puntaje}/5 ({porcentajeAprobacion:F1}%)";
            botonFinalizar.gameObject.SetActive(true);
            iconoAlegre.SetActive(true);
            iconoTriste.SetActive(false);
            botonRepetir.gameObject.SetActive(true);
        }*/
        else
        {
            
            
            textoResultado.text = $"No has aprobado el test del Bloque {bloqueActual}. Revisa el manual de mano de obra calificada e intenta de nuevo o finaliza.\nPuntaje: {puntaje}/5 ({porcentajeAprobacion:F1}%)";
            iconoTriste.SetActive(true);
            iconoAlegre.SetActive(false);
            botonFinalizar.gameObject.SetActive(true);
            botonRepetir.gameObject.SetActive(true);
            ActualizarProgresoTest2();
        }
        // En el método FinalizarTest()
        /*fireBaseControllerMisiones.GuardarPuntajeTest(
            $"Bloque{bloqueActual}",
            numeroIntentoActual,  // Debes llevar un contador de intentos
            puntaje,
            5,
            () => {
                Debug.Log("Puntaje guardado exitosamente");
            }
        );*/
    }

    public void CerrarTest()
    {
        panelTest.SetActive(false);
        botonFinalizar.gameObject.SetActive(false);
        botonRepetir.gameObject.SetActive(false);
        if (camaraTest != null) camaraTest.gameObject.SetActive(false);
        if (camaraJugador != null) camaraJugador.gameObject.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;

        UnityEngine.Debug.Log($"Test del Bloque {bloqueActual} completado. Avanzando al siguiente bloque.");
        bloquesController.CompletarTest();
    }

    //..............
   void ActualizarPuntajesPorBloque(int bloqueActual)
    {
        // Bloque 1: llenar los primeros 5 valores
        if (bloqueActual == 1)
        {
            ExcavacionesTerreno = "15";
            Replantillo = "15";
            ArmaduraAcero = "15";
            TablerosEncofrado = "15";
            HormigonSuelo = "15";
            ColocacionTableros = "15";
            HormigonColumnas = "15";
            PuntalesVigasLosa = "15";
            ArmaduraHierro = "15";
            EncofradoVigas = "15";
            HormigonVigasLosa = "15";
}
        // Bloque 2: mantener anteriores y añadir 2 más
        else if (bloqueActual == 2)
        {
            // Llamamos también el llenado de bloque 1 para garantizar acumulación
            ActualizarPuntajesPorBloque(1);
            
            ColocacionTableros = "15";
            HormigonColumnas = "15";
            
        }
        // Bloque 3: mantener anteriores y añadir 4 más
        else if (bloqueActual == 3)
        {
            ActualizarPuntajesPorBloque(2);
            
            PuntalesVigasLosa = "15";
            ArmaduraHierro = "15";
            EncofradoVigas = "15";
            HormigonVigasLosa = "15";
            NombreReto = "Encofrado de vigas y losa";
        }
    }

    private void GuardarProgresoTest()
    {
        FireBaseControllerMisiones.GetResultadoMisionesTest(DataUsuarios.Instance.username, $" Misión {bloqueActual}", misiones =>
        {

            //int nuevoIntento = (misiones != null) ? misiones.Count + 1 : 1;

            //fireBaseControllerMisiones.OnSaveDataMisiones(nuevoIntento, "Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), null, estado, () => { });
            if (!misiones.ContainsKey($" Misión {bloqueActual}"))
            {
                //ActualizarPuntajesPorBloque(bloqueActual);
                //fireBaseControllerMisiones.UpdateData(misiones.Last().Value.id, $" Misión {bloqueActual}", $"{NombreReto}", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 30, "Excavaciones", 37, $"{puntaje}", $"{porcentajeAprobacion:F1}%", $"{ExcavacionesTerreno}",$"{Replantillo}",$"{ArmaduraAcero}",$"{TablerosEncofrado}",$"{HormigonSuelo}",$"{ColocacionTableros}",$"{HormigonColumnas}",$"{PuntalesVigasLosa}",$"{ArmaduraHierro}",$"{EncofradoVigas}", $"{HormigonVigasLosa}" );

                //fireBaseControllerMisiones.OnSaveData(1, "Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 0, "Excavaciones", 37, $"{puntaje}", $"{porcentajeAprobacion:F1}%", "0", "0", "0", "0", "0", null, null, null, null, null, null);
                fireBaseControllerMisiones.OnSaveDataTest(1, $" Misión { bloqueActual}", "Test de Evaluación", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No Completado", $"{ puntaje}", "5", $"{porcentajeAprobacion:F1}%",  () => { });
                //fireBaseControllerMisiones.CreateEmptyControlPointF2(gameObject);
            }
            else
            {
                FireBaseControllerMisiones.GetResultadoTest(DataUsuarios.Instance.username, $" Misión {bloqueActual}", misionesRes =>
                {
                    if (misionesRes.ContainsKey($"intento{misionesRes.Last().Value.id.ToString("D4")}"))
                    {
                        // Actualiza los puntajes según el bloque actual antes de enviarlos
                        
                        
                        fireBaseControllerMisiones.OnSaveDataTest(misionesRes.Last().Value.id + 1, $" Misión {bloqueActual}", "Test de Evaluación", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), null, "No Completado", $"{puntaje}", "5", $"{porcentajeAprobacion:F1}%",  () => { });
                        //fireBaseControllerMisiones.CreateEmptyControlPointF2(gameObject);
                    }
                });
            }
        });
    }

    private void ActualizarProgresoTest()
    {
        FireBaseControllerMisiones.GetResultadoTest(DataUsuarios.Instance.username, $" Misión {bloqueActual}", misiones =>
        {
            //int nuevoIntento = (misiones != null) ? misiones.Count + 1 : 1;

            //fireBaseControllerMisiones.UpdateDataMisiones(nuevoIntento, "Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), null, estado, () => { });
            if (misiones.ContainsKey($"intento{misiones.Last().Value.id.ToString("D4")}"))
            {
                // Actualiza los puntajes según el bloque actual antes de enviarlos
                //ActualizarPuntajesPorBloque(bloqueActual);
                //fireBaseControllerMisiones.UpdateData(misiones.Last().Value.id, $" Misión {bloqueActual}", NombreReto, DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 37, "Excavaciones", 37, $"{puntaje}", $"{porcentajeAprobacion:F1}% ", ExcavacionesTerreno,
                //Replantillo,
            //ArmaduraAcero,
            //TablerosEncofrado,
            //HormigonSuelo,
            //ColocacionTableros,
            //HormigonColumnas,
            //PuntalesVigasLosa,
            //ArmaduraHierro,
            //EncofradoVigas,
            //HormigonVigasLosa
            //);
                fireBaseControllerMisiones.UpdateDataTest(misiones.Last().Value.id, $" Misión {bloqueActual}", "Test de Evaluación", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Aprobado", $"{ puntaje}", "5", $"{porcentajeAprobacion:F1}%", () => { });
                fireBaseControllerMisiones.ChangeStatusPlayerProgress();
            }
        });
    }
    private void ActualizarProgresoTest2()
    {
        FireBaseControllerMisiones.GetResultadoTest(DataUsuarios.Instance.username, $" Misión {bloqueActual}", misiones =>
        {
            //int nuevoIntento = (misiones != null) ? misiones.Count + 1 : 1;

            //fireBaseControllerMisiones.UpdateDataMisiones(nuevoIntento, "Mision_6", "Encofrado de zapatas y zanjas", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), null, estado, () => { });
            if (misiones.ContainsKey($"intento{misiones.Last().Value.id.ToString("D4")}"))
            {
                // Actualiza los puntajes según el bloque actual antes de enviarlos
               // ActualizarPuntajesPorBloque(bloqueActual);
                //fireBaseControllerMisiones.UpdateData(misiones.Last().Value.id, $" Misión {bloqueActual}", $"{NombreReto}", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "Finalizado", DataUsuarios.Instance.email, DataUsuarios.Instance.nombre, 37, "Excavaciones", 37, $"{puntaje}", $"{porcentajeAprobacion:F1}% ", ExcavacionesTerreno,
                //Replantillo,
            //ArmaduraAcero,
            //TablerosEncofrado,
            //HormigonSuelo,
            //ColocacionTableros,
            //HormigonColumnas,
            //PuntalesVigasLosa,
            //ArmaduraHierro,
            //EncofradoVigas,
            //HormigonVigasLosa );
                fireBaseControllerMisiones.UpdateDataTest(misiones.Last().Value.id, $" Misión {bloqueActual}", "Test de Evaluación", DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), "No Aprobado", $"{ puntaje}", "5", $"{porcentajeAprobacion:F1}%", () => { });
                fireBaseControllerMisiones.ChangeStatusPlayerProgress();
            }
        });
    }
}