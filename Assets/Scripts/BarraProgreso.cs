using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.EventSystems;
using UnityEngine.Audio;

public class BarraProgreso : MonoBehaviour , IPointerDownHandler, IPointerUpHandler {
   
    public VideoPlayer video;
    //public AudioSource audioV;
    [SerializeField]
  private  Slider barra;


    
   // public Slider audioVol; 
    bool slide = false; 
    // Start is called before the first frame update
    void Start()
    {
       // barra = GetComponent<Slider>();
        
    }
    public void OnPointerDown(PointerEventData a)
    {
        slide = true; 
    }
    public void OnPointerUp(PointerEventData b)
    {
        float frame = (float)barra.value * (float)video.frameCount;
        video.frame = (long)frame;
        slide = false;
    }


    // Update is called once per frame
    void Update()
    {
        if (!slide && video.isPlaying)
        {
            barra.value = (float)video.frame / (float)video.frameCount;
        }
    }
    public void volumen()
    {
      //  audioV.volume = audioVol.value;
    }
   
}
