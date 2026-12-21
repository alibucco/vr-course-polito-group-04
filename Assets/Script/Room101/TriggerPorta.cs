using UnityEngine;

public class TriggerPorta : MonoBehaviour
{
    public PortaScorrevole porta;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) porta.Apri();
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) porta.Chiudi();
    }
}
