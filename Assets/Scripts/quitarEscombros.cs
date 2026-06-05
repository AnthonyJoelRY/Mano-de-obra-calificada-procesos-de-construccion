using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class quitarEscombros : MonoBehaviour
{
    //Public Variables
    [Header("Transform Variables")]
    public float RunSpeed = 0.1f;
    public float TurnSpeed = 6.0f;
    private int escombros = 0;
    public bool arboles;
    public bool canExcavar;
    Animator animator;
    public inventario inventario;
    [SerializeField]
    private GameObject herramientaIncorrecta;
    [SerializeField]
    public GameObject tierraQuitada;
    [SerializeField]
    private GameObject gameObjectEscombros;
    void Start()
    {
        animator = GetComponent<Animator>();
        tierraQuitada.SetActive(false);
        herramientaIncorrecta.SetActive(false);
    }

    //Aqui agregamos los condicionales tanto del corte de las diferentes herramientas como de los click al momento de activar las animaciones
    //de cada una de las herramientas correspondientes
    void Update()
    {


        if ((Input.GetKeyDown(KeyCode.Mouse0)))

        {

            if (gameObject.tag == "Herramienta 3")
            {
                animator.SetBool("picar", true);
                animator.SetBool("picarNone", false);
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, 5f))
                {
                    if (hit.collider.tag == "escombro1")
                    {

                        Debug.DrawRay(ray.origin, hit.point);
                        DespawnTimer(GameObject.Find(hit.collider.gameObject.name));
                        print("Escombro 1 retirado!, Total = " + escombros);
                    }

                }
            }
            else if (gameObject.tag == "Herramienta 4")
            {
                animator.SetBool("rastrillar", true);
                animator.SetBool("rastrillarNone", false);
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, 5f))
                {
                    if (hit.collider.tag == "escombro2" || hit.collider.tag == "escombro3")
                    {

                        Debug.DrawRay(ray.origin, hit.point);

                        DespawnTimer(GameObject.Find(hit.collider.gameObject.name));
                        print("Escombro 2 retirado!, Total = " + escombros);
                    }

                }
            }
            else
                    if (gameObject.tag == "Herramienta 5")
            {
                animator.SetBool("palaQuitar", true);
                animator.SetBool("palaNone", false);
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, 5f))
                {
                    if (hit.collider.tag == "escombro4")
                    {
                        Debug.DrawRay(ray.origin, hit.point);
                        DespawnTimer(GameObject.Find(hit.collider.gameObject.name));

                        print("Escombro 2 retirado!");

                    }

                }
            }
            else if (gameObject.tag == "excavadora")
            {
                if (canExcavar == true)
                {
                    if (Input.GetKeyDown(KeyCode.Mouse0))
                    {
                        inventario.cantExcavaciones = 1;
                        tierraQuitada.SetActive(true);
                        animator.SetBool("Excavar", true);
                        animator.SetBool("ExcavarNone", false);
                        canExcavar = false;
                        this.gameObject.GetComponent<ControllerRetro>().cargado = true;
                        this.gameObject.GetComponent<ControllerRetro>().canRetirarRetro = false;
                    }
                }
            }

            if (arboles)
            {
                if (gameObject.name == "Hacha" && gameObjectEscombros.tag == "Arboles")
                {
                    animator.SetBool("hacha_si", true);
                    animator.SetBool("hacha_no", false);
                    animator.SetBool("machete_si", true);
                    animator.SetBool("machete_no", false);
                    herramientaIncorrecta.SetActive(false);
                }
            }
            else
            {
                herramientaIncorrecta.SetActive(true);
                StartCoroutine(mostrarError());
            }
        }
        else
        {
            animator.SetBool("picar", false);
            animator.SetBool("picarNone", true);
            animator.SetBool("rastrillar", false);
            animator.SetBool("rastrillarNone", true);
            animator.SetBool("palaQuitar", false);
            animator.SetBool("palaNone", true);
            animator.SetBool("hacha_si", false);
            animator.SetBool("hacha_no", true);
            animator.SetBool("machete_si", false);
            animator.SetBool("machete_no", true);
            animator.SetBool("Excavar", false);
            animator.SetBool("ExcavarNone", true);
        }
    }
    void DespawnTimer(GameObject gameobject)
    {

        Destroy(gameobject);
        inventario.cantidadEscombrosRecogidos++;
    }
    IEnumerator mostrarError()
    {
        yield return new WaitForSeconds(1f);
        herramientaIncorrecta.SetActive(false);

    }

    private void OnTriggerEnter(Collider other)
    {
        gameObjectEscombros = other.gameObject;
        if (other.gameObject.tag == "WayPointTierraExcavadora")
        {
            canExcavar = true;
        }
        else if (other.gameObject.tag == "Arboles")
        {
            arboles = true;

        }
    }

    private void OnTriggerExit(Collider other)
    {
        gameObjectEscombros = null;
        if (other.gameObject.tag == "WayPointTierraExcavadora")
        {
            canExcavar = false;
        }
        else if (other.gameObject.tag == "Arboles")
        {
            arboles = false;

        }
    }
}
