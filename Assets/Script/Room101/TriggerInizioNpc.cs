using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class TriggerInizioNpc : MonoBehaviour
{
    public NpcSiede npc;
    public float ritardo = 1.5f;
    public bool allUscita = false;
    public bool soloUnaVolta = true;
    public UnityEvent altroAvvio;

    bool attivato;

    void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!allUscita) Avvia(other);
    }

    void OnTriggerExit(Collider other)
    {
        if (allUscita) Avvia(other);
    }

    void Avvia(Collider other)
    {
        Debug.Log("Trigger toccato da " + other.name + " (attivato=" + attivato + ", npc=" + (npc != null) + ")");
        if (attivato && soloUnaVolta) return;
        if (other.GetComponentInParent<CharacterController>() == null) return;

        attivato = true;
        altroAvvio?.Invoke();
        if (npc != null) npc.Invoke(nameof(NpcSiede.VaiASederti), ritardo);
    }
}