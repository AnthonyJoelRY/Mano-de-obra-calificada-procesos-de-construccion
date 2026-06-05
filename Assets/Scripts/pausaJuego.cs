using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;


public class pausaJuego : MonoBehaviour
{
    public bool pause;
    private FirstPersonController fpsScirpt;
    public GameObject panelPausa;

    // Start is called before the first frame update
    void Start()
    {
        panelPausa.SetActive(false);
        fpsScirpt = GameObject.FindGameObjectWithTag("Player").GetComponent<FirstPersonController>();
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
                fpsScirpt.enabled = false;
                Cursor.lockState = CursorLockMode.None;
                panelPausa.SetActive(true);

                Cursor.visible = true;
            }
            else if (!pause)
            {
               
                Time.timeScale = 1;
                fpsScirpt.enabled = true;
                Cursor.lockState = CursorLockMode.Locked;
                panelPausa.SetActive(false);
                Cursor.visible = false;
            }
        }


    }
    public void salir()
    {
        Application.Quit();
    }
}
