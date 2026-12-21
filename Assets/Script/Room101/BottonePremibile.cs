 using UnityEngine;
using UnityEngine.Events;

public class BottonePremibile : MonoBehaviour
{
    public Transform posizionePremuto;   // Bottone_Posizione_Premuto
    public float distanzaMax = 2f;       // da quanto vicino si può premere
    public float velocita = 0.2f;
    public float durataPressione = 0.3f;
    public UnityEvent quandoPremuto;

    Vector3 riposo, premuto, target;
    float timer;

    void Start()
    {
        riposo = transform.position;
        premuto = posizionePremuto.position;
        target = riposo;
    }

    void Update()
    {
        if (UnityEngine.InputSystem.Mouse.current.leftButton.wasPressedThisFrame || UnityEngine.InputSystem.Keyboard.current.eKey.wasPressedThisFrame)
        {
            Camera cam = Camera.main;
            Ray ray = new Ray(cam.transform.position, cam.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, distanzaMax) && hit.transform == transform)
            {
                target = premuto;
                timer = durataPressione;
                quandoPremuto.Invoke();
            }
        }

        if (timer > 0f) { timer -= Time.deltaTime; if (timer <= 0f) target = riposo; }
        transform.position = Vector3.MoveTowards(transform.position, target, velocita * Time.deltaTime);
    }
}