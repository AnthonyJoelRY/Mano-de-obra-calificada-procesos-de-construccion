using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Text;


public class ControladorDatosJuego : MonoBehaviour
{
    public GameObject jugador;
    public string archivoDeGuardado;
    public DatosJuego datosJuego = new DatosJuego();
    public MisionManager misionManager; // Referencia al MisionManager
    // Start is called before the first frame update
    public FireBaseControllerMisiones fireBaseControllerMisiones;
    private void Awake()
    {
        fireBaseControllerMisiones = GameObject.Find("ControllerMisionesFirebase").GetComponent<FireBaseControllerMisiones>();
        //archivoDeGuardado = Application.dataPath + "/datosJuego.json";
        //archivoDeGuardado = Application.dataPath + "/datosJuego.json";
        //Debug.Log("Ruta del archivo: " + archivoDeGuardado);
        jugador = GameObject.FindGameObjectWithTag("Player");

        misionManager = FindObjectOfType<MisionManager>();
        //CargarDatos();
        // ... código existente ...
        misionManager = GameObject.Find("Misiones").GetComponent<MisionManager>();
        misionManager = GameObject.FindObjectOfType<MisionManager>();
    }

    // Update is called once per frame
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C)) {
            CargarDatos();
        }
        if (Input.GetKeyDown(KeyCode.G))
        {
            //GuardarDatos();
        }
    }

    /*private void CargarDatos()
    {
        if (File.Exists(archivoDeGuardado))
        {

            string contenido = File.ReadAllText(archivoDeGuardado);
            datosJuego = JsonUtility.FromJson<DatosJuego>(contenido);

            // Restaurar posición del jugador
            jugador.transform.position = datosJuego.posicion;

            // Restaurar progreso de misiones en el MisionManager
            if (datosJuego.misionesPorBloques != null && misionManager != null)
            {
                misionManager.RestaurarMisiones(datosJuego.misionesPorBloques);
            }
        }

        //Debug.Log("Datos cargados correctamente.");
        
        else
        {
            Debug.Log("El archivo no existe, iniciando nuevo progreso.");
        }

    }*/
    /*private void GuardarDatos()
    {
        DatosJuego nuevosDatos = new DatosJuego()
        {
            posicion = jugador.transform.position,
            misionesPorBloques = misionManager != null ? misionManager.ObtenerMisionesPorBloque() : null
        };
        string cadenaJSON = JsonUtility.ToJson(nuevosDatos, true);
        File.WriteAllText(archivoDeGuardado, cadenaJSON);
        Debug.Log("Datos guardados correctamente.");

    }*/

    //Guardar Datos Misiones
    public void GuardarDatos()    {        DatosJuego nuevosDatos = new DatosJuego()        {            posicion = jugador.transform.position,            misionesPorBloques = misionManager != null ? misionManager.ObtenerMisionesPorBloque() : null        };


        string cadenaJSON = JsonUtility.ToJson(nuevosDatos, true);        Debug.Log("Vamos a probar el metodo de guardar");
        fireBaseControllerMisiones.SetDataAvanceMision(gameObject, cadenaJSON);
        //   File.WriteAllText(archivoDeGuardado, cadenaJSON);
        Debug.Log("Datos guardados correctamente.");    }
    //Cargar Datos Misiones
    private void CargarDatos()    {        FireBaseControllerMisiones.GetResultadoMisionesFase2(DataUsuarios.Instance.username, OnResultadosMisionesRecibidos);

    }           private void OnResultadosMisionesRecibidos(Dictionary<string, DatosJuego> resultados)    {        DatosJuego datosRecuperados = null;        if (resultados != null)

        {            foreach (var item in resultados)            {                string idMision = item.Key;
                datosRecuperados = item.Value;

            }

            // Restaurar posición del jugador
            jugador.transform.position = datosRecuperados.posicion;            Debug.Log(datosRecuperados);
            // Restaurar progreso de misiones en el MisionManager
            if (datosRecuperados.misionesPorBloques != null && misionManager != null)            {                misionManager.RestaurarMisiones(datosRecuperados.misionesPorBloques);            }        }        else        {            Debug.LogWarning("No se encontraron resultados para el usuario.");        }

    }    
}
