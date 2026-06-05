using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FullSerializer;
using Proyecto26;
using System;
using System.Linq;
using FirebaseWebGL.Scripts.FirebaseBridge;


public class FireBaseControllerMisiones : MonoBehaviour
{
    private const string projectId = "civillabutpl-default-rtdb";
    private static readonly string databaseUrl = $"https://{projectId}.firebaseio.com/";
    private static fsSerializer serializer = new fsSerializer();
    public static string fechaInicio;
    private DataMisiones _dataMisiones;
    private DataTest _dataTest;
    public UserDataMisiones _userDataMisiones;
    public bool cargoProgreso;
    public bool cargoProgresoF2;
    public delegate void GetUsersCallback(Dictionary<string, Data> datas);
    public Data _data;
    //private static string url_firebase = "https://simuladormanoobra-default-rtdb.firebaseio.com/";

    //Delegate

    public delegate void PostResultadosCallBack();
    public delegate void GetResultadosCallback(DataMisiones dataMisiones);
    public delegate void GetResultadosCallBack(Dictionary<string, DataMisiones> data_misiones);
    public delegate void GetPuntoControl(Dictionary<String, UserDataMisiones> userData);
    //
    //
    public delegate void GetResultadosMisionesCallBack(Dictionary<string, DatosJuego> data_misonJuegos);

    //Metodo para saber si existe un nodo ya registrado


    public static void GetResultado(string username, string reto, GetResultadosCallBack getResultadosCallBack)
    {
        RestClient.Get(databaseUrl + "sim-mano-obra-calificada-utpl" + "/usuarios" + "/" + username + "/resultadosMisiones/" + reto + ".json").Then(
            response =>
            {
                var responseJson = response.Text;
                var data = fsJsonParser.Parse(responseJson);
                object deserialized = null;
                serializer.TryDeserialize(data, typeof(Dictionary<string, DataMisiones>), ref deserialized);
                var users = deserialized as Dictionary<string, DataMisiones>;
                getResultadosCallBack(users);
            }
        );
    }

    public static void GetResultadoInicio(string username, string reto, GetResultadosCallBack getResultadosCallBack)
    {
        RestClient.Get(databaseUrl + "sim-mano-obra-calificada-utpl" + "/usuarios" + "/" + username + ".json").Then(
            response =>
            {
                var responseJson = response.Text;
                var data = fsJsonParser.Parse(responseJson);
                fsData[] arrData = { data };
                object deserialized = null;
                serializer.TryDeserialize(data, typeof(Dictionary<string, DataMisiones>), ref deserialized);
                var users = deserialized as Dictionary<string, DataMisiones>;
                getResultadosCallBack(users);
            }
        );
    }
    public static void GetResultadoMisiones(string username, string reto, GetResultadosCallBack getResultadosCallBack)
    {
        RestClient.Get(databaseUrl + "sim-mano-obra-calificada-utpl" + "/usuarios" + "/" + username + "/resultadosMisiones" + ".json").Then(
            response =>
            {
                var responseJson = response.Text;
                var data = fsJsonParser.Parse(responseJson);
                fsData[] arrData = { data };
                object deserialized = null;
                serializer.TryDeserialize(data, typeof(Dictionary<string, DataMisiones>), ref deserialized);
                var users = deserialized as Dictionary<string, DataMisiones>;
                getResultadosCallBack(users);
            }
        );
    }

    

    public void GetPointControllUser(GetPuntoControl controllCallback)
    {
        RestClient.Get(databaseUrl + "sim-mano-obra-calificada-utpl" + "/usuarios" + "/" + DataUsuarios.Instance.username + "/PuntoGuardado" + ".json").Then(
        response =>

        {
            var responseJson = response.Text;
            var data = fsJsonParser.Parse(responseJson);
            object deserialized = null;
            serializer.TryDeserialize(data, typeof(Dictionary<string, UserDataMisiones>), ref deserialized);

            var controlPoint = deserialized as Dictionary<string, UserDataMisiones>;

            controllCallback(controlPoint);
            fechaInicio = controlPoint.Values.First().fechaInicioReto;
            var userDataMision = new UserDataMisiones(controlPoint.Values.First().reto, controlPoint.Values.First().nroIntento, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), fechaInicio, controlPoint.Values.First().nombreReto);
            _userDataMisiones = userDataMision;
        }
        ).Catch(err => { Debug.Log(err); }); ;
    }
    
    


    // Metodo para almacenar los resultados de las misiones
    public void OnSaveDataMisiones(int id, string reto, string descripcion_reto, string username, string date_inicio, string date_final, string estado, PostResultadosCallBack postResultadosCallBack)
    {
        //url_firebase + "sim-mano-obra-calificada-utpl" + "/usuarios" + "/" + username + "/resultadosMisiones" + "/" + reto + $"/intento{id}" + ".json"
        DataMisiones dataMisiones = new DataMisiones(id, reto, descripcion_reto, date_inicio, date_final, estado);
        _dataMisiones = dataMisiones;
        RestClient.Put<DataMisiones>(databaseUrl + "sim-mano-obra-calificada-utpl" + "/usuarios" + "/" + DataUsuarios.Instance.username + "/resultadosMisiones" + "/" + reto + $"/intento{id.ToString("D4")}" + ".json", dataMisiones).Then(responses =>
        {
            fechaInicio = responses.fecha_inicio;
            postResultadosCallBack();
        });
    }

    //Nuevo metodo
    public void OnSaveData(int id, string reto, string descripcion_reto, string username, string date_inicio, string date_final, string estado, string correo, string nombres_completos, int actual, string nombre, int total, string puntajeTest, string porcentajeTest,
    // Actividades
    string excavacionesTerreno, string replantillo, string armaduraAcero,
        string tablerosEncofrado, string hormigonSuelo, string colocacionTableros,
        string hormigonColumnas, string puntalesVigasLosa, string armaduraHierro,
        string encofradoVigas, string hormigonVigasLosa)
    {
        Data data1 = new Data(id, reto, descripcion_reto, date_inicio, date_final, estado, correo, nombres_completos, actual, nombre, total,puntajeTest, porcentajeTest, excavacionesTerreno, replantillo, armaduraAcero, tablerosEncofrado, hormigonSuelo, colocacionTableros,
    hormigonColumnas, puntalesVigasLosa, armaduraHierro,
    encofradoVigas, hormigonVigasLosa);
        _data = data1;
        RestClient.Put<Data>("https://civillabutpl-default-rtdb.firebaseio.com/" + "sim-mano-obra-calificada-utpl" + "/" + "usuarios" + "/" + DataUsuarios.Instance.username + "/" + "Retos" + "/" + reto + "/" + "Intentos" + "/" + $"Intento{id.ToString("D4")}" + ".json", data1).Then(
            response =>
            {
                fechaInicio = response.fecha_inicio;
            });
    }

    public void OnPointControlSaveData(GameObject _gameObject)
    {
        if (!cargoProgreso)
        {
            /*var userDataMision = new UserDataMisiones(_dataMisiones.reto, _dataMisiones.id, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), fechaInicio, _dataMisiones.descripcion_reto);
            RestClient.Put<UserDataMisiones>(databaseUrl + "sim-mano-obra-calificada-utpl" + "/usuarios" + "/" + DataUsuarios.Instance.username + "/" + "PuntoGuardado" + ".json", userDataMision).Then(
                response =>
                {
                    Debug.Log("Punto de control creado");
                }
            );*/
            var userDataMision = new UserDataMisiones(_dataMisiones.reto, _dataMisiones.id, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), fechaInicio, _dataMisiones.descripcion_reto);
            var path = $"sim-mano-obra-calificada-utpl/usuarios/{DataUsuarios.Instance.username}/PuntoGuardado/Fase1";
            var jsonPuntoGuardado = JsonUtility.ToJson(userDataMision);
            Debug.Log(jsonPuntoGuardado);
            FirebaseDatabase.UpdateJSON(path, jsonPuntoGuardado, _gameObject.name, "DisplayInfo", "DisplayErrorObject");
            Debug.Log("Hola1");
        }
        else
        {
            /*var userDataMision = new UserDataMisiones(_dataMisiones.reto, _dataMisiones.id, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), fechaInicio, _dataMisiones.descripcion_reto);
            RestClient.Put<UserDataMisiones>(databaseUrl + "sim-mano-obra-calificada-utpl" + "/usuarios" + "/" + DataUsuarios.Instance.username + "/" + "PuntoGuardado" + ".json", userDataMision).Then(
                response =>
                {
                    Debug.Log("Punto de control creado");
                }
            );*/
            var userDataMision = new UserDataMisiones(_dataMisiones.reto, _dataMisiones.id, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), fechaInicio, _dataMisiones.descripcion_reto);
            var path = $"sim-mano-obra-calificada-utpl/usuarios/{DataUsuarios.Instance.username}/PuntoGuardado/Fase1";
            var jsonPuntoGuardado = JsonUtility.ToJson(userDataMision);
            Debug.Log(jsonPuntoGuardado);
            FirebaseDatabase.UpdateJSON(path, jsonPuntoGuardado, _gameObject.name, "DisplayInfo", "DisplayErrorObject");
            Debug.Log("Hola2");
        }
    }

    

    public void CreateEmptyControlPoint(GameObject _gameObject)
    {
        var path = $"sim-mano-obra-calificada-utpl/usuarios/{DataUsuarios.Instance.username}/PuntoGuardado/Fase1";
        var userDataMision = new UserDataMisiones("", 0, "", "", "");
        var jsonData = JsonUtility.ToJson(userDataMision);
        FirebaseDatabase.PostJSON(path, jsonData, _gameObject.name, "DisplayInfo", "DisplayErrorObject");
    }
    

    public void UpdateStatusData(GameObject _gameObject)
    {
        var path = $"sim-mano-obra-calificada-utpl/usuarios/{DataUsuarios.Instance.username}/ResultadosMisiones/{_dataMisiones.reto}/intento{_dataMisiones.id.ToString("D4")}";
        var dataMisiones = new DataMisiones(_dataMisiones.id, _dataMisiones.reto, _dataMisiones.descripcion_reto, fechaInicio, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), "Sesión caducada");
        var jsonData = JsonUtility.ToJson(dataMisiones);
        FirebaseDatabase.PostJSON(path, jsonData, _gameObject.name, "DisplayInfo", "DisplayErrorObject");
    }

    public void UpdateDataMisiones(int id, string reto, string descripcion_reto, string username, string date_final, string estado, PostResultadosCallBack postResultadosCallBack)
    {
        DataMisiones dataMisiones = new DataMisiones(id, reto, descripcion_reto, fechaInicio, date_final, estado);
        RestClient.Put<DataMisiones>(databaseUrl + "sim-mano-obra-calificada-utpl" + "/usuarios" + "/" + username + "/resultadosMisiones" + "/" + reto + $"/intento{id.ToString("D4")}" + ".json", dataMisiones).Then(responses =>
        {
            postResultadosCallBack();
        });
    }
    //UpdateData Implementado

    public void UpdateStatusDataRetos2(GameObject _gameObject)
    {
        var path = $"sim-mano-obra-calificada-utpl/usuarios/{DataUsuarios.Instance.username}/Retos/{_data.reto}/Intentos/Intento{_data.id.ToString("D4")}";
        var data = new Data(_data.id, _data.reto, _data.descripcion_reto, fechaInicio, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), "Sesión caducada", _data.correo, _data.nombres_completos, _data.actual, _data.nombre, _data.total, _data.puntajeTest, _data.porcentajeTest, _data.excavacionesTerreno, _data.replantillo, _data.armaduraAcero, _data.tablerosEncofrado, _data.hormigonSuelo, _data.colocacionTableros,
    _data.hormigonColumnas, _data.puntalesVigasLosa, _data.armaduraHierro, _data.encofradoVigas, _data.hormigonVigasLosa);
        var jsonData = JsonUtility.ToJson(data);
        FirebaseDatabase.UpdateJSON(path, jsonData, _gameObject.name, "DisplayInfo", "DisplayErrorObject");
    }
    public void UpdateStatusDataRetos(string reto, string descripcion_reto, string username, string date_final, string estado, string correo, string nombres_completos, int actual, string nombre, int total, string puntajeTest, string porcentajeTest, // Actividades
    string excavacionesTerreno, string replantillo, string armaduraAcero,
        string tablerosEncofrado, string hormigonSuelo, string colocacionTableros,
        string hormigonColumnas, string puntalesVigasLosa, string armaduraHierro,
        string encofradoVigas, string hormigonVigasLosa, GameObject _gameObject)
    {
        var path = $"sim-mano-obra-calificada-utpl/usuarios/{DataUsuarios.Instance.username}/Retos/{_data.reto}/Intentos/Intento{_data.id.ToString("D4")}";
        var data = new Data(_data.id, reto, descripcion_reto, fechaInicio, date_final, estado, correo, nombres_completos, actual, nombre, total, puntajeTest, porcentajeTest, excavacionesTerreno, replantillo, armaduraAcero, tablerosEncofrado, hormigonSuelo, colocacionTableros,
    hormigonColumnas, puntalesVigasLosa, armaduraHierro, encofradoVigas, hormigonVigasLosa);
        var jsonData = JsonUtility.ToJson(data);
        FirebaseDatabase.UpdateJSON(path, jsonData, _gameObject.name, "DisplayInfo", "DisplayErrorObject");
    }


    public void UpdateData(int id, string reto, string descripcion_reto, string username, string date_final, string estado, string correo, string nombres_completos, int actual, string nombre, int total, string puntajeTest, string porcentajeTest,
    // Actividades
    string excavacionesTerreno, string replantillo, string armaduraAcero,
        string tablerosEncofrado, string hormigonSuelo, string colocacionTableros,
        string hormigonColumnas, string puntalesVigasLosa, string armaduraHierro,
        string encofradoVigas, string hormigonVigasLosa)
    {
        Data data = new Data(id, reto, descripcion_reto, fechaInicio, date_final, estado, correo, nombres_completos, actual, nombre, total, puntajeTest, porcentajeTest, excavacionesTerreno, replantillo, armaduraAcero, tablerosEncofrado, hormigonSuelo, colocacionTableros,
    hormigonColumnas, puntalesVigasLosa, armaduraHierro, encofradoVigas, hormigonVigasLosa);
        RestClient.Put("https://civillabutpl-default-rtdb.firebaseio.com/" + "sim-mano-obra-calificada-utpl" + "/" + "usuarios" + "/" + username + "/" + "Retos" + "/" + reto + "/" + "Intentos" + "/" + $"Intento{id.ToString("D4")}" + ".json", data).Then(
            response =>
            {
                Debug.Log("Data actualizada con éxito");
            });
    }
    public void ChangeStatusPlayerProgress()
    {
        StartCoroutine(ContadorStatus());
    }

    IEnumerator ContadorStatus () {
        yield return new WaitForSecondsRealtime(2);
        cargoProgreso = false;
        
    }
    
    public void DisplayInfo(string info)
    {
        Debug.Log(info);
    }

    /********Fase2******/
    public void ChangeStatusPlayerProgressF2()
    {
        StartCoroutine(ContadorStatusF2());
    }

    IEnumerator ContadorStatusF2()
    {
        yield return new WaitForSecondsRealtime(2);
        
        cargoProgresoF2 = false;
    }

    
    public void OnPointControlSaveDataF2(GameObject _gameObject)
    {
        
        if (!cargoProgresoF2)
        {
            
            /*var userDataMision = new UserDataMisiones(_dataMisiones.reto, _dataMisiones.id, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), fechaInicio, _dataMisiones.descripcion_reto);
            RestClient.Put<UserDataMisiones>(databaseUrl + "sim-mano-obra-calificada-utpl" + "/usuarios" + "/" + DataUsuarios.Instance.username + "/" + "PuntoGuardado" + ".json", userDataMision).Then(
                response =>
                {
                    Debug.Log("Punto de control creado");
                }
            );*/
            var userDataMision = new UserDataMisiones(_dataMisiones.reto, _dataMisiones.id, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), fechaInicio, _dataMisiones.descripcion_reto);
            var path = $"sim-mano-obra-calificada-utpl/usuarios/{DataUsuarios.Instance.username}/PuntoGuardado/Fase2";
            var jsonPuntoGuardado2 = JsonUtility.ToJson(userDataMision);
            Debug.Log(jsonPuntoGuardado2);
            FirebaseDatabase.UpdateJSON(path, jsonPuntoGuardado2, _gameObject.name, "DisplayInfo", "DisplayErrorObject");
            Debug.Log("Hola1");
        }
        else
        {
        
            /*var userDataMision = new UserDataMisiones(_dataMisiones.reto, _dataMisiones.id, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), fechaInicio, _dataMisiones.descripcion_reto);
            RestClient.Put<UserDataMisiones>(databaseUrl + "sim-mano-obra-calificada-utpl" + "/usuarios" + "/" + DataUsuarios.Instance.username + "/" + "PuntoGuardado" + ".json", userDataMision).Then(
                response =>
                {
                    Debug.Log("Punto de control creado");
                }
            );*/
            var userDataMision = new UserDataMisiones(_dataMisiones.reto, _dataMisiones.id, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), fechaInicio, _dataMisiones.descripcion_reto);
            var path = $"sim-mano-obra-calificada-utpl/usuarios/{DataUsuarios.Instance.username}/PuntoGuardado/Fase2";
            var jsonPuntoGuardado2 = JsonUtility.ToJson(userDataMision);
            Debug.Log(jsonPuntoGuardado2);
            FirebaseDatabase.UpdateJSON(path, jsonPuntoGuardado2, _gameObject.name, "DisplayInfo", "DisplayErrorObject");
            Debug.Log("Hola2");
        }
    }
    //public void OnPointControlSaveDataF22(GameObject _gameObject)
    //{
    // if (!cargoProgresoF2)
    //{
    /*var userDataMision = new UserDataMisiones(_dataMisiones.reto, _dataMisiones.id, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), fechaInicio, _dataMisiones.descripcion_reto);
    RestClient.Put<UserDataMisiones>(databaseUrl + "sim-mano-obra-calificada-utpl" + "/usuarios" + "/" + DataUsuarios.Instance.username + "/" + "PuntoGuardado" + ".json", userDataMision).Then(
        response =>
        {
            Debug.Log("Punto de control creado");
        }
    );*/
    //var userDataMision = new UserDataMisiones(_dataMisiones.reto, _dataMisiones.id, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), fechaInicio, _dataMisiones.descripcion_reto);
    //var path = $"sim-mano-obra-calificada-utpl/usuarios/{DataUsuarios.Instance.username}/PuntoGuardado/Fase2";
    //var jsonPuntoGuardado2 = JsonUtility.ToJson(userDataMision);
    // Debug.Log(jsonPuntoGuardado2);
    //FirebaseDatabase.UpdateJSON(path, jsonPuntoGuardado2, _gameObject.name, "DisplayInfo", "DisplayErrorObject");
    // Debug.Log("Hola1");
    //}
    //else
    //{
    /*var userDataMision = new UserDataMisiones(_dataMisiones.reto, _dataMisiones.id, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), fechaInicio, _dataMisiones.descripcion_reto);
    RestClient.Put<UserDataMisiones>(databaseUrl + "sim-mano-obra-calificada-utpl" + "/usuarios" + "/" + DataUsuarios.Instance.username + "/" + "PuntoGuardado" + ".json", userDataMision).Then(
        response =>
        {
            Debug.Log("Punto de control creado");
        }
    );*/
    //var userDataMision = new UserDataMisiones(_dataMisiones.reto, _dataMisiones.id, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), fechaInicio, _dataMisiones.descripcion_reto);
    //var path = $"sim-mano-obra-calificada-utpl/usuarios/{DataUsuarios.Instance.username}/PuntoGuardado/Fase2";
    //var jsonPuntoGuardado2 = JsonUtility.ToJson(userDataMision);
    //Debug.Log(jsonPuntoGuardado2);
    //FirebaseDatabase.UpdateJSON(path, jsonPuntoGuardado2, _gameObject.name, "DisplayInfo", "DisplayErrorObject");
    //Debug.Log("Hola2");
    //}
    //}

  
    public void UpdateStatusDataF2(GameObject _gameObject)
    {
        var path = $"sim-mano-obra-calificada-utpl/usuarios/{DataUsuarios.Instance.username}/ResultadosMisiones/{_dataMisiones.reto}/intento{_dataMisiones.id.ToString("D4")}";
        var dataMisiones = new DataMisiones(_dataMisiones.id, _dataMisiones.reto, _dataMisiones.descripcion_reto, fechaInicio, System.DateTime.Now.ToString("HH:mm:ss dd MMMM, yyyy"), "Sesión caducada");
        var jsonData = JsonUtility.ToJson(dataMisiones);
        FirebaseDatabase.PostJSON(path, jsonData, _gameObject.name, "DisplayInfo", "DisplayErrorObject");
    }

    public void CreateEmptyControlPointF2(GameObject _gameObject)
    {
        var path = $"sim-mano-obra-calificada-utpl/usuarios/{DataUsuarios.Instance.username}/PuntoGuardado/Fase2";
        // Obtener la posición actual del jugador desde el GameObject
        //Vector3 posicionJugador = _gameObject.transform.position;

        var userDataMision = new UserDataMisiones("", 0, "", "", "");
        var jsonData = JsonUtility.ToJson(userDataMision);
        FirebaseDatabase.PostJSON(path, jsonData, _gameObject.name, "DisplayInfo", "DisplayErrorObject");
    }
    public void CreateEmptyControlPointF22(GameObject _gameObject)
    {
        var path = $"sim-mano-obra-calificada-utpl/usuarios/{DataUsuarios.Instance.username}/PuntoGuardado/Fase2";
        var userDataMision = new UserDataMisiones("", 0, "", "", "");
        var jsonData = JsonUtility.ToJson(userDataMision);
        FirebaseDatabase.PostJSON(path, jsonData, _gameObject.name, "DisplayInfo", "DisplayErrorObject");
    }

    //Guardar Datos Avances Fase 2
    /*public void SetDataAvanceMision(GameObject _gameObject, string json)    {        var path = $"sim-mano-obra-calificada-utpl/usuarios/{DataUsuarios.Instance.username}/AvancesMisiones/Fase2/{_dataMisiones.reto}/intento{_dataMisiones.id.ToString("D4")}";


        RestClient.Put<UserDataMisiones>(databaseUrl + "sim-mano-obra-calificada-utpl" + "/usuarios" + "/" + DataUsuarios.Instance.username + "/" + "AvancesMisiones/Fase2" + "/intento" + _dataMisiones.id.ToString("D4") + ".json", json).Then(            response =>            {                Debug.Log("Punto de control creado");            }        );

        //  FirebaseDatabase.PostJSON(path, json, _gameObject.name, "DisplayInfo", "DisplayErrorObject"); //Comentado para ejecutar dentro Unity
    }*/
    public void SetDataAvanceMision(GameObject _gameObject, string json)    {        var path = $"sim-mano-obra-calificada-utpl/usuarios/{DataUsuarios.Instance.username}/AvancesMisiones/Fase2/{_dataMisiones.reto}/intento{_dataMisiones.id.ToString("D4")}";


        RestClient.Put<UserDataMisiones>(databaseUrl + "sim-mano-obra-calificada-utpl" + "/usuarios" + "/" + DataUsuarios.Instance.username + "/" + "AvancesMisiones/Fase2" + "/intento" + _dataMisiones.id.ToString("D4") + ".json", json).Then(            response =>            {                Debug.Log("Punto de control creado");            }        );

        FirebaseDatabase.PostJSON(path, json, _gameObject.name, "DisplayInfo", "DisplayErrorObject");
    }
    //Recuperar Datos Avances Fase 2
    public static void GetResultadoMisionesFase2(string username, GetResultadosMisionesCallBack GetResultadosMisionesCallBack)    {        RestClient.Get(databaseUrl + "sim-mano-obra-calificada-utpl" + "/usuarios" + "/" + username + "/AvancesMisiones/Fase2/" + ".json").Then(            response =>            {                var responseJson = response.Text;                var data = fsJsonParser.Parse(responseJson);                Debug.Log("Vamos a probar esto de recuperar\n" + data);
                object deserialized = null;                serializer.TryDeserialize(data, typeof(Dictionary<string, DatosJuego>), ref deserialized);                var bloqueMisiones = deserialized as Dictionary<string, DatosJuego>;                GetResultadosMisionesCallBack(bloqueMisiones);            }        );    }



    /******TEST****/

    public static void GetResultadoTest(string username, string reto, GetResultadosCallBack getResultadosCallBack)
    {
        RestClient.Get(databaseUrl + "sim-mano-obra-calificada-utpl" + "/usuarios" + "/" + username + "/PuntajeTest/" + reto + ".json").Then(
            response =>
            {
                var responseJson = response.Text;
                var data = fsJsonParser.Parse(responseJson);
                object deserialized = null;
                serializer.TryDeserialize(data, typeof(Dictionary<string, DataMisiones>), ref deserialized);
                var users = deserialized as Dictionary<string, DataMisiones>;
                getResultadosCallBack(users);
            }
        );
    }

    public static void GetResultadoInicioTest(string username, string reto, GetResultadosCallBack getResultadosCallBack)
    {
        RestClient.Get(databaseUrl + "sim-mano-obra-calificada-utpl" + "/usuarios" + "/" + username + ".json").Then(
            response =>
            {
                var responseJson = response.Text;
                var data = fsJsonParser.Parse(responseJson);
                fsData[] arrData = { data };
                object deserialized = null;
                serializer.TryDeserialize(data, typeof(Dictionary<string, DataMisiones>), ref deserialized);
                var users = deserialized as Dictionary<string, DataMisiones>;
                getResultadosCallBack(users);
            }
        );
    }

    public static void GetResultadoMisionesTest(string username, string reto, GetResultadosCallBack getResultadosCallBack)
    {
        RestClient.Get(databaseUrl + "sim-mano-obra-calificada-utpl" + "/usuarios" + "/" + username + "/PuntajeTest" + ".json").Then(
            response =>
            {
                var responseJson = response.Text;
                var data = fsJsonParser.Parse(responseJson);
                fsData[] arrData = { data };
                object deserialized = null;
                serializer.TryDeserialize(data, typeof(Dictionary<string, DataMisiones>), ref deserialized);
                var users = deserialized as Dictionary<string, DataMisiones>;
                getResultadosCallBack(users);
            }
        );
    }

    


    // Metodo para almacenar los resultados del test
    public void OnSaveDataTest(int id, string reto, string descripcion_reto, string username, string date_inicio, string date_final, string estado, string puntaje, string total_preguntas, string porcentaje, PostResultadosCallBack postResultadosCallBack)
    {
        //url_firebase + "sim-mano-obra-calificada-utpl" + "/usuarios" + "/" + username + "/resultadosMisiones" + "/" + reto + $"/intento{id}" + ".json"
        DataTest dataTest = new DataTest(id, reto, descripcion_reto, date_inicio, date_final, estado, puntaje, total_preguntas, porcentaje);
        _dataTest = dataTest;
        RestClient.Put<DataTest>(databaseUrl + "sim-mano-obra-calificada-utpl" + "/usuarios" + "/" + DataUsuarios.Instance.username + "/PuntajeTest" + "/" + reto + $"/intento{id.ToString("D4")}" + ".json", dataTest).Then(responses =>
        {
            fechaInicio = responses.fecha_inicio;
            postResultadosCallBack();
        });
    }

    public void UpdateDataTest(int id, string reto, string descripcion_reto, string username, string date_final, string estado, string puntaje, string total_preguntas, string porcentaje, PostResultadosCallBack postResultadosCallBack)
    {
        DataTest dataTest = new DataTest(id, reto, descripcion_reto, fechaInicio, date_final, estado, puntaje, total_preguntas, porcentaje);
        RestClient.Put<DataTest>(databaseUrl + "sim-mano-obra-calificada-utpl" + "/usuarios" + "/" + username + "/PuntajeTest" + "/" + reto + $"/intento{id.ToString("D4")}" + ".json", dataTest).Then(responses =>
        {
            postResultadosCallBack();
        });
    }

}

/*[Serializable]
public class DataMisiones
{
    public int id;
    public string reto;
    public string descripcion_reto;
    public string fecha_inicio;
    public string fecha_finalizado;
    public string estado;
   
    // se puede incluir un timer para saber cuanto tiempo demora el estudiante en completar X reto

    public DataMisiones(int id, string reto, string descripcion_reto, string fecha_inicio, string fecha_finalizado, string estado)
    {
        this.id = id;
        this.reto = reto;
        this.descripcion_reto = descripcion_reto;
        this.fecha_inicio = fecha_inicio;
        this.estado = estado;
        this.fecha_finalizado = fecha_finalizado;
        
    }
}*/
[Serializable]
public class DataMisiones
{
    public int id;
    public string reto;
    public string descripcion_reto;
    public string fecha_inicio;
    public string fecha_finalizado;
    public string estado;

  
    // se puede incluir un timer para saber cuanto tiempo demora el estudiante en completar X reto

    public DataMisiones(int id, string reto, string descripcion_reto, string fecha_inicio, string fecha_finalizado, string estado)
    {
        this.id = id;
        this.reto = reto;
        this.descripcion_reto = descripcion_reto;
        this.fecha_inicio = fecha_inicio;
        this.estado = estado;
        this.fecha_finalizado = fecha_finalizado;

    }
}
[Serializable]
public class Data
{
    public int id;
    public string reto;
    public string descripcion_reto;
    public string fecha_inicio;
    public string fecha_finalizado;
    public string estado;

    public string correo;
    public string nombres_completos;
    public int actual;
    public string nombre;
    public int total;

    // Actividades de todas las misiones
    public string excavacionesTerreno;
    public string replantillo;
    public string armaduraAcero;
    public string tablerosEncofrado;
    public string hormigonSuelo;
    public string colocacionTableros;
    public string hormigonColumnas;
    public string puntalesVigasLosa;
    public string armaduraHierro;
    public string encofradoVigas;
    public string hormigonVigasLosa;

    //Actividades Del test
    public string puntajeTest;
    public string porcentajeTest;
    // se puede incluir un timer para saber cuanto tiempo demora el estudiante en completar X reto

    public Data(int id, string reto, string descripcion_reto, string fecha_inicio, string fecha_finalizado, string estado, string correo, string nombres_completos, int actual,  string nombre, int total, string puntajeTest, string porcentajeTest, string excavacionesTerreno, string replantillo, string armaduraAcero,
        string tablerosEncofrado, string hormigonSuelo, string colocacionTableros,
        string hormigonColumnas, string puntalesVigasLosa, string armaduraHierro,
        string encofradoVigas, string hormigonVigasLosa)
    {
        this.id = id;
        this.reto = reto;
        this.descripcion_reto = descripcion_reto;
        this.fecha_inicio = fecha_inicio;
        this.estado = estado;
        this.fecha_finalizado = fecha_finalizado;

        this.correo = correo;
        this.nombres_completos = nombres_completos;
        this.actual = actual;
        this.nombre = nombre;
        this.total = total;

        // Actividades
        this.excavacionesTerreno = excavacionesTerreno;
        this.replantillo = replantillo;
        this.armaduraAcero = armaduraAcero;
        this.tablerosEncofrado = tablerosEncofrado;
        this.hormigonSuelo = hormigonSuelo;
        this.colocacionTableros = colocacionTableros;
        this.hormigonColumnas = hormigonColumnas;
        this.puntalesVigasLosa = puntalesVigasLosa;
        this.armaduraHierro = armaduraHierro;
        this.encofradoVigas = encofradoVigas;
        this.hormigonVigasLosa = hormigonVigasLosa;

        //Actividades del test
        this.puntajeTest = puntajeTest;
        this.porcentajeTest = porcentajeTest;


    }
}

[Serializable]
public class DataTest
{
    public int id;
    public string reto;
    public string descripcion_reto;
    public string fecha_inicio;
    public string fecha_finalizado;
    public string estado;
    public string puntaje;
    public string total_preguntas;
    public string porcentaje;
    // se puede incluir un timer para saber cuanto tiempo demora el estudiante en completar X reto

    public DataTest(int id, string reto, string descripcion_reto, string fecha_inicio, string fecha_finalizado, string estado, string puntaje, string total_preguntas, string porcentaje)
    {
        this.id = id;
        this.reto = reto;
        this.descripcion_reto = descripcion_reto;
        this.fecha_inicio = fecha_inicio;
        this.estado = estado;
        this.fecha_finalizado = fecha_finalizado;
        this.puntaje = puntaje;
        this.total_preguntas = total_preguntas;
        this.porcentaje = porcentaje;
    }
}
