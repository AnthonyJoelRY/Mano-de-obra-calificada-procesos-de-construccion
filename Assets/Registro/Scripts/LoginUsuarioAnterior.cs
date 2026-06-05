
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;
using TMPro;
using FirebaseWebGL.Scripts.FirebaseBridge;
using FirebaseWebGL.Examples.Utils;
using FirebaseWebGL.Scripts.Objects;
using Registro.Scripts.Comprobaciones;
using Proyecto26;
using System.Collections.Generic;
using FullSerializer;

public class LoginUsuarioAnterior : MonoBehaviour
{
    public TMP_InputField IF_Email_Fb;
    public TMP_InputField IF_Password_Fb;
    public TextMeshProUGUI outputText;

    public static string User_Email;
    public static string User_Password;

    public GameObject Loading_Background;
    public GameObject Panel_Ingrese_Datos_Completos;
    public GameObject Panel_Ingrese_Con_Microsoft;
    public GameObject Panel_Opcion_Escena;
    public GameObject Panel_Espera;
    public GameObject Panel_Datos_Incorrectos;
    public Button btnLogin;
    private String UriUtpl = "https://campus3d.utpl.edu.ec/virtopsia-admin/api/authentication";
    //private String UriUtpl = "https://utplvirtopsia.ms2sgroup.com/virtopsia-admin/api/authentication";
    //private String authKey = "dKp9FfIjJL85AfuS8aZzHYUxlQw09AHW6EoiE4o7sZds3qFVuwpCxXFegA6AxGZ";

    //[SerializeField]
    //private User user;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return)) {
            IniciarSesion();
        }
    }


    public void IniciarSesion()
    {
        btnLogin.GetComponent<Button>().interactable = false;
        Panel_Espera.SetActive(true);
        User_Email = IF_Email_Fb.text;
        User_Password = IF_Password_Fb.text;
        UserUtpl newUserPost = new UserUtpl(User_Email, User_Password);
        string jsonUser = JsonUtility.ToJson(newUserPost);
        //Debug.Log(JsonUtility.ToJson(newUserPost, true));
        RestClient.Request(new RequestHelper
        {
            Uri = UriUtpl,
            Method = "POST",
            Timeout = 30,
            /*Headers = new Dictionary<string, string>{
                {"Authorization", $"{authKey}"}, {"Content-Type", "application/json"}
            },*/
            BodyString = jsonUser
        }).Then(response =>
        {
            Debug.Log(response.Text);
            var responseJson = response.Text;
            var data = fsJsonParser.Parse(responseJson);
            DataUsuarios.Instance.GetUsersData(data.AsDictionary["fullName"].ToString().Replace("\"", ""), data.AsDictionary["username"].ToString().Replace("\"", ""), data.AsDictionary["username"].ToString().Replace("\"", "") + "@utpl.edu.ec");
            Panel_Opcion_Escena.SetActive(true);
            Panel_Espera.SetActive(false);
        }).Catch(err => Panel_Datos_Incorrectos.SetActive(true));
    }

    public void Cerrar_Panel_Datos_Incorrectos () {
        Panel_Datos_Incorrectos.SetActive(false);
        Panel_Espera.SetActive(false);
        btnLogin.GetComponent<Button>().interactable = true;
    }

    public void Timer_Loading()
    {
        Loading_Background.SetActive(true);
        Panel_Opcion_Escena.SetActive(false);
        gameObject.GetComponent<SaveData>().writeNewUser(DataUsuarios.Instance.nombre, DataUsuarios.Instance.email, DataUsuarios.Instance.username, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"));
        SceneManager.LoadScene("scene");
        CargarNivel("scene");
    }


    public void CargarNivel(String SceneName)
    {
        StartCoroutine(CargarAsync(SceneName));

    }

    public Slider Slider;

    IEnumerator CargarAsync(String SceneName)
    {
        AsyncOperation Operación = SceneManager.LoadSceneAsync(SceneName);
        Operación.allowSceneActivation = false;
        while (!Operación.isDone)
        {
            float Progreso = Mathf.Clamp01(Operación.progress / .9f);
            Debug.Log(Progreso);
            Slider.value = Progreso;
            //Operación.allowSceneActivation = user.sesionIniciada;
            yield return null;
        }
    }

    IEnumerator CargarPanelEspera() {
        yield return new WaitForSeconds(7.0f);
        Panel_Espera.SetActive(false);
    } 


    //Codigo para cambiar de escena y activar el tutorial
    public void Cambiar_Scena_Tutorial()
    {
        Loading_Background.SetActive(true);
        Panel_Opcion_Escena.SetActive(false);
        CargarNivel("campusUTPLOptimizado_New_Tutorial_new");

    }

    public void ActivarPanel()
    {
        if (Comprobaciones.email_bien_escrito(IF_Email_Fb.text) == true && IF_Password_Fb.text != "")
        {

            Panel_Opcion_Escena.SetActive(true);
        }
        else
        {
            Panel_Opcion_Escena.SetActive(false);
        }
    }

    public void DisplayInfo(string info)
    {
        ActivarPanel();
    }

    public void DisplayErrorObject(string error)
    {
        var parsedError = StringSerializationAPI.Deserialize(typeof(FirebaseError), error) as FirebaseError;
        Comprobaciones.DisplayError(outputText, parsedError.message);
    }
}

/*[Serializable]
public class UserUtpl
{
    public string username;
    public string password;

    public UserUtpl(string username, string password)
    {
        this.username = username;
        this.password = password;
    }
}*/
