using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZoomMira : MonoBehaviour
{
    [SerializeField]
    private GameObject laser;
    public Texture textScope;
    public Camera scopeCamera;
    public Rect rCamera = new Rect(0, 0, 196, 196);
    public Rect rScope = new Rect(0, 0, 308, 308);
    public bool enableAim = false, delante = false;
    public GameObject panelZoom;
    // Start is called before the first frame update

    private void Start()
    {
        panelZoom.SetActive(false);
        laser.SetActive(false);
    }
    void OnGUI()
    {
        if (enableAim)
        {
            rCamera.x = (Screen.width - rCamera.width) / 2;
            rCamera.y = (Screen.height - rCamera.height) / 2;
            rScope.x = (Screen.width - rScope.width) / 2;
            rScope.y = (Screen.height - rScope.height) / 2;
            scopeCamera.pixelRect = rCamera;
            scopeCamera.enabled = true;
            GUI.DrawTexture(rScope, textScope, ScaleMode.ScaleToFit, true, 0);
        }
        else
        {
            scopeCamera.enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (delante == true)
        {
            enableAim = Input.GetMouseButton(1);
            panelZoom.SetActive(true);
            laser.SetActive(true);
        }
        else
        {
            enableAim = false;
            laser.SetActive(false);
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "nivelZoom")
        {
            delante = true;
            panelZoom.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "nivelZoom")
        {
            delante = false;
            panelZoom.SetActive(false);
        }
    }
}
