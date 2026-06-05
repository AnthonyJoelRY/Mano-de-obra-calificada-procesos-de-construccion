using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Linq;

public class Registrarse : MonoBehaviour
{
    // Start is called before the first frame update
    //Botones
    [SerializeField]
    private GameObject panel_inicio_sesion;
    [SerializeField]
    private GameObject panel_registro;
    //Inputs y dropdown
    [SerializeField]
    private TMP_InputField input_nombres;
    [SerializeField]
    private TMP_InputField input_cedula;
    [SerializeField]
    private TMP_InputField input_correo;

    [SerializeField]
    private TMP_InputField input_ciudad;
    //Variable para capturar dropdown
    private string nivel_instruccion;
    private string sexo;
    private string username;
    //Label
    [SerializeField]
    private TextMeshProUGUI txtCamposVacios;
    //Cambio de escena
    [SerializeField]
    private string scenaName;
    //Guardar datos
    [SerializeField]
    private SaveData savedata;
    void Start()
    {
        panel_registro.SetActive(true);

        sexo = "Masculino";
        nivel_instruccion = "Primarios";
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void btn_registarse()
    {

        panel_registro.SetActive(true);
    }
    public void btn_registrar()
    {
        validarCampos();

    }

    private void validarCampos()
    {
        if (input_nombres.text == "")
        {
            txtCamposVacios.text = " Campo vacio.Ingrese su nombre";
        }
        else if (input_cedula.text.Equals(""))
        {
            txtCamposVacios.text = "Campo vacio.Ingrese su cedula  por favor";
        }
        else if (input_correo.text.Equals(""))
        {
            txtCamposVacios.text = "Campo vacio.Ingrese su correo  por favor";
        }
        else if (input_ciudad.text.Equals(""))
        {
            txtCamposVacios.text = "Campo vacio.Ingrese su ciudad  por favor";
        }
        else
        {
            SceneManager.LoadScene(scenaName);
            List<string> list = new List<string>();
            list = input_correo.text.Split('@').ToList();
            username = list.First();
           // savedata.writeNewUser(input_nombres.text, username, input_cedula.text, input_ciudad.text, nivel_instruccion, sexo, System.DateTime.Now.ToString("HH:mm:ss; dd MMMM yyyy"), input_correo.text);
           // DataUsuarios.Instance.GetUsersData(input_nombres.text, input_cedula.text, username, input_ciudad.text, nivel_instruccion, sexo);
        }

    }

    public void changeDropdownSex(int value)
    {
        switch (value)
        {
            case 0:
                sexo = "Masculino";

                break;
            case 1:
                sexo = "Femenino";
                break;
        }
    }
    public void changeDropdownInstruction(int value)
    {
        switch (value)
        {
            case 0:
                nivel_instruccion = "Primarios";

                break;
            case 1:
                nivel_instruccion = "Secundarios";
                break;
            case 2:
                nivel_instruccion = "Superiores";
                break;
        }
    }

    public void volver()
    {
        panel_inicio_sesion.SetActive(true);
        panel_registro.SetActive(false);
    }
}
