using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;
using UnityEngine.UI;

public class Indicaciones : MonoBehaviour
{
    [SerializeField]
    private FirstPersonController player;
    [SerializeField]
    private Button btnSiguiente;
    [SerializeField]
    private Button btnAceptar;
    [SerializeField]
    private Button btnIngresar;
    [SerializeField]
    private Button btnEntrar;
    [SerializeField]
    private GameObject panelInfdicaciones;
    [SerializeField]
    private GameObject panelIndicaciones2;
    [SerializeField]
    private GameObject panelFasesIndicaciones;
    [SerializeField]
    private GameObject panelPracticaIndicaciones;
    public GameObject panelProgresoPendiente;
    private inventario _inventario;
    private interaccionNPC interaccionNPC;
    private FireBaseControllerMisiones fireBaseControllerMisiones;
    // Start is called before the first frame update

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    void Awake()
    {
        _inventario = GameObject.Find("inventario").GetComponent<inventario>();
        interaccionNPC = GameObject.Find("Constructor IdleBreathing").GetComponent<interaccionNPC>();
        fireBaseControllerMisiones = GameObject.Find("ControllerMisionesFirebase").GetComponent<FireBaseControllerMisiones>();
    }
    void Start()
    {
        panelInfdicaciones.SetActive(true);
        panelIndicaciones2.SetActive(false);
        panelFasesIndicaciones.SetActive(false);
        //panelPracticaIndicaciones.SetActive(false);
        player.enabled = false;
        darFuncionbtn();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void funcionBtnSiguiente()
    {
        panelInfdicaciones.SetActive(false);
        panelIndicaciones2.SetActive(true);
        panelFasesIndicaciones.SetActive(false);
        //panelPracticaIndicaciones.SetActive(false);
        player.enabled = false;
    }
    private void funcionBtnAceptar()
    {
        panelInfdicaciones.SetActive(false);
        panelIndicaciones2.SetActive(false);
        panelFasesIndicaciones.SetActive(true);
        //panelPracticaIndicaciones.SetActive(false);
        player.enabled = false;
    }
    /*private void funcionBtnIngresar()
    {
        panelInfdicaciones.SetActive(false);
        panelIndicaciones2.SetActive(false);
        panelFasesIndicaciones.SetActive(false);
        panelPracticaIndicaciones.SetActive(true);
        player.enabled = false;
    }*/

    /*private void funcionBtnEntrar()
    {
        panelInfdicaciones.SetActive(false);
        panelIndicaciones2.SetActive(false);
        panelFasesIndicaciones.SetActive(false);
        panelPracticaIndicaciones.SetActive(false);
        if (fireBaseControllerMisiones.cargoProgreso)
        {
            panelProgresoPendiente.SetActive(true);
        }
        else
        {
            player.enabled = true;
        }
    }*/

    private void funcionBtnIngresar()
    {
        panelInfdicaciones.SetActive(false);
        panelIndicaciones2.SetActive(false);
        panelFasesIndicaciones.SetActive(false);
        //panelPracticaIndicaciones.SetActive(false);
        if (fireBaseControllerMisiones.cargoProgreso)
        {
            panelProgresoPendiente.SetActive(true);
        }
        else
        {
            player.enabled = true;
        }
    }

    public void funcionSiguienteProgresoAceptar (string reto) {
        player.enabled = true;

        switch (reto)
        {
            case "Mision_1":
            interaccionNPC.mision1Control = true;
            break;
            case "Mision_2":
            _inventario.couroutineStarted1 = true;
            ///
            interaccionNPC.nivelar = true;
            interaccionNPC.mision2Control = true;
            interaccionNPC.contClick = 3;
            break;
            case "Mision_3":
            _inventario.couroutineStarted2 = true;
            ///
            interaccionNPC.primeraParte = true;
            interaccionNPC.mision3Control = true;
            interaccionNPC.contClick = 5;
            break;
            case "Mision_4":
            _inventario.couroutineStarted3 = true;
            ///
            interaccionNPC.mCaballetes = true;
            interaccionNPC.mision4Control = true;
            interaccionNPC.contClick = 7;
            break;
            case "Mision_5":
            _inventario.couroutineStarted4 = true;
            ///
            interaccionNPC.mSosenimiento = true;
            interaccionNPC.mision5Control = true;
            interaccionNPC.contClick = 9;
            break;
        }
    }
    public void darFuncionbtn()
    {
        btnSiguiente.onClick.RemoveAllListeners();
        btnSiguiente.onClick.AddListener(() => funcionBtnSiguiente());

        btnAceptar.onClick.RemoveAllListeners();
        btnAceptar.onClick.AddListener(() => funcionBtnAceptar());

        btnIngresar.onClick.RemoveAllListeners();
        btnIngresar.onClick.AddListener(() => funcionBtnIngresar());

        /*btnEntrar.onClick.RemoveAllListeners();
        btnEntrar.onClick.AddListener(() => funcionBtnEntrar());*/
    }
    
}
