using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class activarParticulas : MonoBehaviour
{
   [ SerializeField] private ParticleSystem m_particleSystem = null;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {

        if (other.gameObject.tag =="Player") {
            m_particleSystem.Play();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            m_particleSystem.Stop();
        }
    }
}
