using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AgarrarObjeto : MonoBehaviour
{
    public string _tagObjects = "Herramienta1";

    [Space(10)]
    public Sprite texturaManoCerrada;
    public Sprite textturaManoAbierta;
    bool canMove;
    bool isMoving;
    float distance;
    public activarHerramienta activarHerramientas;
    RaycastHit tempHit;
    Rigidbody rbTemp;
    public bool cogioCaballete;
    public bool cogioNivel;
    public bool cogioPala;
    public bool cogioEstaca;
    public bool cogioSostenimiento;
    GameObject tempObject;
    Camera mainCamera;
    GameObject objClosedHand;
    GameObject objOpenHand;

    public string nombreObjeto;

    public TextMeshProUGUI textoMision;
    public Image UIImagen;


    void Start()
    {
        //UIImagen = GameObject.Find("imagenReferencia").GetComponent<Image>();
        UIImagen.sprite = Resources.Load<Sprite>("Sprites/None");
        activarHerramientas = this.gameObject.GetComponent<activarHerramienta>();
    }

    void Awake()
    {
        distance = 2;
        mainCamera = Camera.main;

        //automatic set layer in player
        GameObject refTemp = transform.root.gameObject;
        refTemp.layer = 2;
        foreach (Transform trans in refTemp.GetComponentsInChildren<Transform>(true))
        {
            trans.gameObject.layer = 2;
        }
        //
        float tempDistance = 0.3f;
        float tempfloatNear = mainCamera.nearClipPlane;
        if (tempfloatNear >= tempDistance)
        {
            tempDistance = tempfloatNear + 0.05f;
        }
        if (texturaManoCerrada)
        {
            objClosedHand = new GameObject("objHandTextureClosed");
            objClosedHand.transform.parent = this.transform;
            objClosedHand.AddComponent<SpriteRenderer>().sprite = texturaManoCerrada;
            objClosedHand.transform.localPosition = new Vector3(0.0f, 0.0f, tempDistance);
            objClosedHand.transform.localScale = new Vector3(0.05f, 0.05f, 0.05f);
            objClosedHand.transform.localRotation = Quaternion.identity;
            objClosedHand.SetActive(false);
        }
        if (textturaManoAbierta)
        {
            objOpenHand = new GameObject("objHandTextureOpen");
            objOpenHand.transform.parent = this.transform;
            objOpenHand.AddComponent<SpriteRenderer>().sprite = textturaManoAbierta;
            objOpenHand.transform.localPosition = new Vector3(0.0f, 0.0f, tempDistance);
            objOpenHand.transform.localScale = new Vector3(0.05f, 0.05f, 0.05f);
            objOpenHand.transform.localRotation = Quaternion.identity;
            objOpenHand.SetActive(false);


        }
    }

    void Update()
    {
        //raycast camera forward

        if (Physics.Raycast(transform.position, transform.forward, out tempHit, 7))
        {
            if (Vector3.Distance(transform.position, tempHit.point) <= 6 && tempHit.transform.CompareTag(_tagObjects))
            {
                canMove = true;
            }
            else
            {
                canMove = false;
            }
            //
            if (Input.GetKeyDown(KeyCode.Mouse0) && canMove)
            {
                if (tempHit.rigidbody)
                {
                    tempHit.rigidbody.useGravity = true;
                    distance = Vector3.Distance(transform.position, tempHit.point);
                    tempObject = tempHit.transform.gameObject;
                    nombreObjeto = tempHit.transform.gameObject.name;
                    activarHerramientasImagenes(nombreObjeto);

                }


            }
        }
        else
        {
            canMove = false;

        }



        if (tempObject)
        {
            rbTemp = tempObject.GetComponent<Rigidbody>();
        }


        /*
        //sprite elements
        if (canMove && !isMoving && textturaManoAbierta)
        {
            objClosedHand.SetActive(false);
            objOpenHand.SetActive(true);
            //nombreObjeto = tempHit.transform.gameObject.ToString();


            if (nombreObjeto == "nivel")
            {
                nameObject.text = "";
                print("Escogido nivel");
            }
            else
            {
                nameObject.text = nombreObjeto;
            }



        }
        else if (isMoving && texturaManoCerrada)
        {
            objClosedHand.SetActive(true);
            objOpenHand.SetActive(false);
        }
        else
        {
            objClosedHand.SetActive(false);
            objOpenHand.SetActive(false);
            nameObject.text = "";
        }
        */
    }

    void FixedUpdate()
    {
        if (tempObject)
        {
            rbTemp = tempObject.GetComponent<Rigidbody>();


        }
    }

    public void activarHerramientasImagenes(string nombreObjeto)
    {
        switch (nombreObjeto)
        {
            case "Hacha":
                activarHerramientas.activaHerramientaSeleccionada(0);
                cogioCaballete = false;
                cogioNivel = false;
                cogioEstaca = false;
                cogioPala = false;
                cogioSostenimiento = false;
                textoMision.text = ("Hacha");
                UIImagen.sprite = Resources.Load<Sprite>("Sprites/hacha");
                print("si hacha");
                break;
            case "Machete":
                activarHerramientas.activaHerramientaSeleccionada(1);
                cogioCaballete = false;
                cogioNivel = false;
                cogioEstaca = false;
                cogioPala = false;
                cogioSostenimiento = false;
                textoMision.text = ("Machete");
                UIImagen.sprite = Resources.Load<Sprite>("Sprites/machete");
                break;
            case "Pico":
                activarHerramientas.activaHerramientaSeleccionada(2);
                cogioCaballete = false;
                cogioNivel = false;
                cogioEstaca = false;
                cogioPala = false;
                cogioSostenimiento = false;
                textoMision.text = ("Pico");
                UIImagen.sprite = Resources.Load<Sprite>("Sprites/pico");
                break;
            case "Pala":
                activarHerramientas.activaHerramientaSeleccionada(3);
                cogioCaballete = false;
                cogioNivel = false;
                cogioEstaca = false;
                cogioPala = false;
                cogioSostenimiento = false;
                textoMision.text = ("Pala");
                UIImagen.sprite = Resources.Load<Sprite>("Sprites/pala");
                break;
            case "Rastrillo":
                activarHerramientas.activaHerramientaSeleccionada(4);
                cogioCaballete = false;
                cogioNivel = false;
                cogioEstaca = false;
                cogioPala = false;
                cogioSostenimiento = false;
                textoMision.text = ("Rastrillo");
                UIImagen.sprite = Resources.Load<Sprite>("Sprites/rastrillo");
                break;
            case "Caballete":
                activarHerramientas.activaHerramientaSeleccionada(5);
                cogioCaballete = true;
                cogioNivel = false;
                cogioEstaca = false;
                cogioPala = false;
                cogioSostenimiento = false;
                textoMision.text = ("Caballete");
                UIImagen.sprite = Resources.Load<Sprite>("Sprites/caballete");
                break;
            case "nivel":
                activarHerramientas.activaHerramientaSeleccionada(6);
                cogioCaballete = false;
                cogioNivel = true;
                cogioEstaca = false;
                cogioPala = false;
                cogioSostenimiento = false;
                textoMision.text = ("Equialtímetro");
                UIImagen.sprite = Resources.Load<Sprite>("Sprites/equialtimetro");
                break;
            case "Estaca":
                activarHerramientas.activaHerramientaSeleccionada(7);
                cogioCaballete = false;
                cogioEstaca = true;
                cogioNivel = false;
                cogioPala = false;
                cogioSostenimiento = false;
                textoMision.text = ("Estaca");
                UIImagen.sprite = Resources.Load<Sprite>("Sprites/Estaca");
                break;
            case "Pala_Carretilla":
                activarHerramientas.activaHerramientaSeleccionada(8);
                cogioCaballete = false;
                cogioPala = true;
                cogioNivel = false;
                cogioEstaca = false;
                cogioSostenimiento = false;
                textoMision.text = ("Pala");
                UIImagen.sprite = Resources.Load<Sprite>("Sprites/pala");
                break;
            case "Sostenimiento":
                activarHerramientas.activaHerramientaSeleccionada(9);
                cogioCaballete = false;
                cogioNivel = false;
                cogioEstaca = false;
                cogioPala = false;
                cogioSostenimiento = true;
                textoMision.text = ("Sostenimiento");
                UIImagen.sprite = Resources.Load<Sprite>("Sprites/Sostenimiento");
                break;
            case "Serrucho":
                activarHerramientas.activaHerramientaSeleccionada(10);
                cogioCaballete = false;
                cogioNivel = false;
                cogioPala = false;
                cogioSostenimiento = false;
                textoMision.text = ("Serrucho");
                UIImagen.sprite = Resources.Load<Sprite>("Sprites/serrucho");
                break;
        }
    }

    public void activarHerramientasImagenesInt(int numObjeto)
    {
        switch (numObjeto)
        {
            case 0:
                activarHerramientas.activaHerramientaSeleccionada(numObjeto);
                cogioCaballete = false;
                textoMision.text = ("Hacha");
                UIImagen.sprite = Resources.Load<Sprite>("Sprites/hacha");
                print("si hacha");
                break;

            case 1:
                activarHerramientas.activaHerramientaSeleccionada(numObjeto);
                cogioCaballete = false;
                textoMision.text = ("Machete");
                UIImagen.sprite = Resources.Load<Sprite>("Sprites/machete");
                break;

            case 2:
                activarHerramientas.activaHerramientaSeleccionada(numObjeto);
                cogioCaballete = false;
                textoMision.text = ("Pico");
                UIImagen.sprite = Resources.Load<Sprite>("Sprites/pico");

                break;

            case 3:
                activarHerramientas.activaHerramientaSeleccionada(numObjeto);
                cogioCaballete = false;
                textoMision.text = ("Pala");
                UIImagen.sprite = Resources.Load<Sprite>("Sprites/pala");
                break;

            case 4:
                activarHerramientas.activaHerramientaSeleccionada(numObjeto);
                cogioCaballete = false;
                textoMision.text = ("Rastrillo");
                UIImagen.sprite = Resources.Load<Sprite>("Sprites/rastrillo");
                break;
            case 5:
                activarHerramientas.activaHerramientaSeleccionada(numObjeto);
                cogioCaballete = true;
                textoMision.text = ("Caballete");
                UIImagen.sprite = Resources.Load<Sprite>("Sprites/caballete");
                break;
            case 6:
                activarHerramientas.activaHerramientaSeleccionada(numObjeto);
                cogioCaballete = false;
                cogioNivel = true;
                textoMision.text = ("Equialtímetro");
                UIImagen.sprite = Resources.Load<Sprite>("Sprites/equialtimetro");
                break;
            case 7:
                activarHerramientas.activaHerramientaSeleccionada(numObjeto);
                cogioCaballete = false;
                cogioNivel = false;
                textoMision.text = ("Estaca");
                UIImagen.sprite = Resources.Load<Sprite>("Sprites/Estaca");
                break;
            case 8:
                activarHerramientas.activaHerramientaSeleccionada(numObjeto);
                cogioCaballete = false;
                textoMision.text = ("Pala");
                UIImagen.sprite = Resources.Load<Sprite>("Sprites/pala");
                break;
            case 9:
                activarHerramientas.activaHerramientaSeleccionada(numObjeto);
                cogioCaballete = false;
                textoMision.text = ("Sostenimiento");
                UIImagen.sprite = Resources.Load<Sprite>("Sprites/Sostenimiento");
                break;
            case 10:
                activarHerramientas.activaHerramientaSeleccionada(numObjeto);
                cogioCaballete = false;
                textoMision.text = ("Serrucho");
                UIImagen.sprite = Resources.Load<Sprite>("Sprites/serrucho");
                break;
        }
    }
}
