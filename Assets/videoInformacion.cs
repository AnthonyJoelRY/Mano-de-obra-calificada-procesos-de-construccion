using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityStandardAssets.Characters.FirstPerson;

public class videoInformacion : MonoBehaviour
{
    [SerializeField] private Button btnReproducir;
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private GameObject interfazVideo;
    [SerializeField] private Button btnPausa, btnPlay;
    [SerializeField] public bool isPause,interactuar;
    [SerializeField] private GameObject panel_presione;
    [SerializeField] private GameObject panelAyuda;
    public FirstPersonController fpsScirpt;
    public bool presione,saltar;
    // Start is called before the first frame update
    void Start()
    {
        interfazVideo.SetActive(false);
        btnReproducir.gameObject.SetActive(false);
        panelAyuda.SetActive(false);
    }
    public void pararJuego(bool estado, int time)
    {

        fpsScirpt = GameObject.FindGameObjectWithTag("Player").GetComponent<FirstPersonController>();
      //  Time.timeScale = time;
        fpsScirpt.enabled = !estado;

    

        Cursor.visible = estado;
    }
    
    // Update is called once per frame
        void Update()
    {
        if (presione && Input.GetKeyDown(KeyCode.F))
        {
            interactuar = !interactuar;

            if (interactuar)
            {
                panelAyuda.SetActive(false);
                pararJuego(presione, 0);
                Cursor.lockState = CursorLockMode.None;
                repruducirVideo();

            }
            else
            {

              
               

            }

        } else
        {
            panelAyuda.SetActive(true);
        }
        if (videoPlayer.isPrepared)
        {
            if (videoPlayer.isPlaying)
            {
                interfazVideo.SetActive(true);
                btnReproducir.gameObject.SetActive(false);
                panel_presione.SetActive(false);
                if (Input.GetKeyDown(KeyCode.E))
                {
                    videoPlayer.Stop();
                    interfazVideo.SetActive(false);
                    pararJuego(false, 1);
                    Cursor.lockState = CursorLockMode.Locked;
                }
            }
            else
            {
                if (isPause)
                {
                    if (Input.GetKeyDown(KeyCode.E))
                    {
                        videoPlayer.Stop();
                        interfazVideo.SetActive(false);
                        pararJuego(false, 1);
                        Cursor.lockState = CursorLockMode.Locked;
                    }
                }
                else
                {
                    print("Holllllllllllllllllllllllllllll");
                    interfazVideo.SetActive(false);
                
                    videoPlayer.Stop();
                    pararJuego(false, 1);
                    Cursor.lockState = CursorLockMode.Locked;
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            print("Entro");
            // darFuncionbtn();
            presione = true;

            panel_presione.SetActive(true);
         
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            btnReproducir.gameObject.SetActive(false);
            panel_presione.SetActive(false);
            presione = false;
        }
    }
    private void repruducirVideo()
    {
        videoPlayer.Play();
        
    }
    private void darFuncionbtn()
    {
        btnReproducir.onClick.RemoveAllListeners();
        btnReproducir.onClick.AddListener(() => repruducirVideo());
    }
    public void pausa()
    {
        isPause = true;
        btnPausa.gameObject.SetActive(false);
        btnPlay.gameObject.SetActive(true);
        videoPlayer.Pause();
    }
    public void play()
    {
        isPause = false;
        btnPausa.gameObject.SetActive(true);
        btnPlay.gameObject.SetActive(false);
        videoPlayer.Play();
    }
}
