using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

[RequireComponent(typeof(NavMeshAgent), typeof(Animator))]
public class NpcSiede : MonoBehaviour
{
    [Header("Punti")]
    public Transform puntoAvvicinamento;      // Seat_Approach
    public Transform puntoSeduta;             // Seat_Point

    [Header("Movimento")]
    public float velocitaCammino = 0.9f;      // la camminata "Injured" e' lenta
    public float distanzaArrivo = 0.15f;
    public float tempoRotazione = 0.6f;       // gira verso la sedia prima di sedersi

    [Header("Sedersi")]
    public float durataSedersi = 2.2f;        // circa la durata di Stand_to_Sit_Idle
    public Vector3 offsetSeduta = Vector3.zero; // aggiusta l'NPC seduto (spazio locale di Seat_Point)
    public float rotazioneExtraY = 0f;        // metti 180 se l'NPC si siede girato al contrario

    [Header("Avvio")]
    public bool partiSubito = false;
    public float ritardoPartenza = 1f;

    [Header("Eventi")]
    public UnityEvent onSeduto;

    NavMeshAgent agente;
    Animator anim;
    bool inCammino, seduto;

    static readonly int HashVelocita = Animator.StringToHash("Velocita");
    static readonly int HashSiediti = Animator.StringToHash("Siediti");

    void Awake()
    {
        agente = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        anim.applyRootMotion = false;
        agente.speed = velocitaCammino;
        agente.stoppingDistance = distanzaArrivo;
        agente.acceleration = 2f;
        agente.angularSpeed = 180f;
    }

    void Start()
    {
        if (!agente.isOnNavMesh)
            Debug.LogWarning(name + ": non e' sul NavMesh. Controlla il bake e che Position Y sia ~0.");
        if (partiSubito) Invoke(nameof(VaiASederti), ritardoPartenza);
    }

    // Richiamabile da un UnityEvent (per esempio On Collegata della presa)
    public void VaiASederti()
    {
        if (seduto || inCammino) return;
        if (!agente.isOnNavMesh) return;
        agente.isStopped = false;
        agente.SetDestination(puntoAvvicinamento.position);
        inCammino = true;
    }

    void Update()
    {
        if (!seduto && agente.enabled)
            anim.SetFloat(HashVelocita, agente.velocity.magnitude, 0.1f, Time.deltaTime);

        if (inCammino && !agente.pathPending &&
            agente.remainingDistance <= agente.stoppingDistance + 0.05f)
        {
            inCammino = false;
            StartCoroutine(Siediti());
        }
    }

    IEnumerator Siediti()
    {
        agente.isStopped = true;
        agente.updateRotation = false;
        anim.SetFloat(HashVelocita, 0f);

        // 1. si gira come la sedia mentre e' ancora in piedi (Breathing_Idle)
        Quaternion rotFinale = puntoSeduta.rotation * Quaternion.Euler(0f, rotazioneExtraY, 0f);
        Quaternion r0 = transform.rotation;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(tempoRotazione, 0.01f);
            transform.rotation = Quaternion.Slerp(r0, rotFinale, t);
            yield return null;
        }

        // 2. parte Stand_to_Sit_Idle, poi l'Animator passa da solo a Sitting_Idle
        agente.enabled = false;
        anim.SetTrigger(HashSiediti);

        // 3. porta il personaggio sulla seduta mentre fa l'animazione
        Vector3 p0 = transform.position;
        Vector3 target = puntoSeduta.TransformPoint(offsetSeduta);
        t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(durataSedersi, 0.01f);
            float k = Mathf.SmoothStep(0f, 1f, t);
            transform.position = Vector3.Lerp(p0, target, k);
            transform.rotation = rotFinale;
            yield return null;
        }

        seduto = true;
        onSeduto?.Invoke();
    }
}
