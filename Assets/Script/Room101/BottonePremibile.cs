using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class BottonePremibile : MonoBehaviour
{
    public Transform posizionePremuto;   // Bottone_Posizione_Premuto
    public float distanzaMax = 2f;
    public float velocita = 0.2f;
    public float durataPressione = 1f;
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
        bool click = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool tasto = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;

        if (click || tasto)
        {
            Camera cam = Camera.main;
            Ray ray = new Ray(cam.transform.position, cam.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, distanzaMax, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                Debug.Log("Raggio colpisce: " + hit.collider.name);
                if (hit.transform == transform || hit.transform.IsChildOf(transform))
                {
                    target = premuto;
                    timer = durataPressione;
                    quandoPremuto.Invoke();
                }
            }
            else Debug.Log("Raggio non colpisce niente");
        }

        if (timer > 0f)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f) target = riposo;
        }

        transform.position = Vector3.MoveTowards(transform.position, target, velocita * Time.deltaTime);
    }
}