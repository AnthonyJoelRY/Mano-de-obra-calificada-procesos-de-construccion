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
using System.Text;
using UnityEngine.Networking;
using FullSerializer;

public class LoginUsuario : MonoBehaviour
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

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            IniciarSesion();
        }
    }

    public void IniciarSesion()
    {
        btnLogin.interactable = false;
        Panel_Espera.SetActive(true);

        User_Email = IF_Email_Fb.text;
        User_Password = IF_Password_Fb.text;

        if (UriUtpl.Contains("campus3d.utpl.edu.ec"))
        {
            // Reutiliza lógica del WebService.Login directamente
            StartCoroutine(LoginCampus3D(User_Email, User_Password));
        }
        else
        {
            UserUtpl newUserPost = new UserUtpl(User_Email, User_Password);
            string jsonUser = JsonUtility.ToJson(newUserPost);

            RestClient.Request(new RequestHelper
            {
                Uri = UriUtpl,
                Method = "POST",
                Timeout = 30,
                BodyString = jsonUser
            }).Then(response =>
            {
                var responseJson = response.Text;
                var data = fsJsonParser.Parse(responseJson);
                DataUsuarios.Instance.GetUsersData(
                    data.AsDictionary["fullName"].ToString().Replace("\"", ""),
                    data.AsDictionary["username"].ToString().Replace("\"", ""),
                    data.AsDictionary["username"].ToString().Replace("\"", "") + "@utpl.edu.ec"
                );
                Panel_Opcion_Escena.SetActive(true);
                Panel_Espera.SetActive(false);
            }).Catch(err => Panel_Datos_Incorrectos.SetActive(true));
        }
    }

    IEnumerator LoginCampus3D(string username, string password)
    {
        string url = UriUtpl;
        string tokenSeguridad = "dKp9FfIjJL85AfuS8aZzHYUxlQw09AHW6EoiE4o7sZds3qFVuwpCxXFegA6AxGZ";
        string json = JsonUtility.ToJson(new UserUtpl(username, password));

        UnityWebRequest uwr = new UnityWebRequest(url, "POST");
        byte[] jsonToSend = Encoding.UTF8.GetBytes(json);
        uwr.uploadHandler = new UploadHandlerRaw(jsonToSend);
        uwr.downloadHandler = new DownloadHandlerBuffer();
        uwr.SetRequestHeader("Content-Type", "application/json");
        uwr.SetRequestHeader("Authorization", tokenSeguridad);
        uwr.SetRequestHeader("Accept", "application/json");

        yield return uwr.SendWebRequest();

        if (uwr.result == UnityWebRequest.Result.Success)
        {
            string text = uwr.downloadHandler.text;

            if (text.Contains("errorMessage"))
            {
                Panel_Datos_Incorrectos.SetActive(true);
            }
            else
            {
                try
                {
                    var data = fsJsonParser.Parse(text);
                    string fullName = data.AsDictionary["fullName"].ToString().Replace("\"", "");
                    string userNameParsed = data.AsDictionary["username"].ToString().Replace("\"", "");
                    string email = userNameParsed + "@utpl.edu.ec";

                    DataUsuarios.Instance.GetUsersData(fullName, userNameParsed, email);

                    Panel_Opcion_Escena.SetActive(true);
                }
                catch (System.Exception e)
                {
                    Debug.LogError("Error al interpretar respuesta del login: " + e.Message);
                    Panel_Datos_Incorrectos.SetActive(true);
                }
            }
        }
        else
        {
            Debug.LogError("Error al conectar: " + uwr.error);
            Panel_Datos_Incorrectos.SetActive(true);
        }

        Panel_Espera.SetActive(false);
        btnLogin.interactable = true;
    }

    public void Cerrar_Panel_Datos_Incorrectos()
    {
        Panel_Datos_Incorrectos.SetActive(false);
        Panel_Espera.SetActive(false);
        btnLogin.interactable = true;
    }

    public void Timer_Loading()
    {
        Loading_Background.SetActive(true);
        Panel_Opcion_Escena.SetActive(false);
        gameObject.GetComponent<SaveData>().writeNewUser(
            DataUsuarios.Instance.nombre,
            DataUsuarios.Instance.email,
            DataUsuarios.Instance.username,
            System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy")
        );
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
            yield return null;
        }
    }

    IEnumerator CargarPanelEspera()
    {
        yield return new WaitForSeconds(7.0f);
        Panel_Espera.SetActive(false);
    }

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

[Serializable]
public class UserUtpl
{
    public string username;
    public string password;

    public UserUtpl(string username, string password)
    {
        this.username = username;
        this.password = password;
    }
}
