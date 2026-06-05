using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlAnim : MonoBehaviour
{
    [Header("Animaciones")]
    [SerializeField] private Animator animator;
    [SerializeField] private bool repori1 = false;


    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();

        if (animator != null)
            animator.enabled = false;

    }

    void Update()
    {
        if (!repori1 != null)
            if (Input.GetKeyDown(KeyCode.E) && !repori1)
                PlayAnimation();
    }

    public void PlayAnimation()
    {
        if (animator != null)
            repori1 = true;
        animator.enabled = true;

        StartCoroutine(pararAnimacion());

    }

    IEnumerator pararAnimacion()
    {
        yield return new WaitForSeconds(6f);

        animator.enabled = false;
        repori1 = false;
    
    }
}
