using UnityEngine;

public class TriggerPorta : MonoBehaviour
{
    public enum Azione { Apri, Chiudi }

    public PortaScorrevole porta;
    public Azione azione = Azione.Apri;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (azione == Azione.Apri) porta.Apri();
        else porta.Chiudi();
    }
}
