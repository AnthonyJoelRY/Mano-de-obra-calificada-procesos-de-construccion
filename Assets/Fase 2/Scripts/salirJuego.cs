using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;
using UnityEngine.UI;
using UnityEditor;


public class salirJuego : MonoBehaviour
{
    public bool pause;
    //private FirstPersonController fpsScript;
    public GameObject panelPausa;
    private FirstPersonController fpsScript;

    // Start is called before the first frame update
    void Start()
    {
        panelPausa.SetActive(false);
        fpsScript = GameObject.FindGameObjectWithTag("Player").GetComponent<FirstPersonController>();
        //fpsScirpt = GameObject.FindGameObjectWithTag("Player").GetComponent<FirstPersonController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            pause = !pause;
            if (pause)
            {
               
                Time.timeScale = 0;
                fpsScript.enabled = false;
                Cursor.lockState = CursorLockMode.None;
                panelPausa.SetActive(true);

                Cursor.visible = true;
            }
            else if (!pause)
            {
               
                Time.timeScale = 1;
                fpsScript.enabled = true;
                Cursor.lockState = CursorLockMode.Locked;
                panelPausa.SetActive(false);
                Cursor.visible = false;
            }
        }


    }
    public void salir()
    {
#if UNITY_EDITOR

        UnityEditor.EditorApplication.isPlaying = false;

#else
        UnityEngine.Debug.LogError("Salir del juego");
        Application.Quit();
#endif
    }
}
