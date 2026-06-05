using System.Diagnostics;
using UnityEngine;

public class BloquesController1 : MonoBehaviour
{
    [SerializeField] private MonoBehaviour[] npcsBloques; // Scripts de los NPCs para cada bloque
    [SerializeField] private GameObject finalm; // Scripts de los NPCs para cada bloque
    [SerializeField] private StopGame stpgm; // Scripts de los NPCs para cada bloque
    [SerializeField] private GameObject npc4; // NPC4

    private int bloqueActual = 0;
    void Start()
    {
        npc4.SetActive(false);
    }

    public void AvanzarAlSiguienteBloque()
    {
        if (bloqueActual < npcsBloques.Length - 1)
        {
            npcsBloques[bloqueActual].gameObject.SetActive(false);
            npcsBloques[bloqueActual].enabled = false;
            bloqueActual++;
            npcsBloques[bloqueActual].gameObject.SetActive(true);
        }
        else
        {
            FinalizarFase();
        }
    }

    private void FinalizarFase()
    {
        UnityEngine.Debug.Log("¡Fase completada! Felicidades.");
        //stpgm.pararJuego(false, 1);
        //finalm.gameObject.SetActive(true);
        npc4.SetActive(true);

    }
}
