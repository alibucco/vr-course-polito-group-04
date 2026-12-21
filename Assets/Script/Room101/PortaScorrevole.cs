using UnityEngine;

public class PortaScorrevole : MonoBehaviour
{
    public float altezza = 2.1f;
    public float velocita = 1.5f;

    Vector3 chiusa, aperta, target;

    void Start()
    {
        chiusa = transform.position;
        aperta = chiusa + Vector3.up * altezza;
        target = chiusa;
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, target, velocita * Time.deltaTime);
    }

    public void Apri()   { target = aperta; }
    public void Chiudi() { target = chiusa; }
}