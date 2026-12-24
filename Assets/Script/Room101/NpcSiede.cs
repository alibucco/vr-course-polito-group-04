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
    public float velocitaCammino = 0.9f;
    public float distanzaArrivo = 0.15f;
    public float tempoRotazione = 0.6f;

    [Header("Sedersi")]
    public float durataSedersi = 2.2f;
    public float offsetAltezza = -0.45f;   // altezza dei piedi rispetto a Seat_Point (negativo = piu' in basso)
    public float bacinoAvanti = 0f;        // posizione del bacino rispetto a Seat_Point, lungo lo sguardo
    public float inclinazioneIndietro = 11f;   // gradi di inclinazione del busto verso lo schienale
    public float rotazioneExtraY = 0f;     // 180 se si siede girato al contrario

    [Header("Testa nel casco")]
    public Transform cascoA;                       // Casco_Attacco_Rosso
    public Transform cascoB;                       // Casco_Attacco_Blu
    public float altezzaBacinoSopraSeduta = 0.1f;  // quanto sta sopra la seduta il bacino da seduto

    [Header("Avvio")]
    public bool partiSubito = false;
    public float ritardoPartenza = 1f;

    [Header("Eventi")]
    public UnityEvent onSeduto;

    NavMeshAgent agente;
    Animator anim;
    bool inCammino, inSedersi, seduto;
    float tSedersi;
    Vector3 pInizio;
    Quaternion rotFinale;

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

    public void VaiASederti()
    {
        if (seduto || inCammino || inSedersi) return;
        if (!agente.isOnNavMesh) { Debug.LogWarning(name + " non e' sul NavMesh"); return; }
        if (puntoAvvicinamento == null || puntoSeduta == null) { Debug.LogWarning("Punti non assegnati"); return; }

        agente.isStopped = false;
        agente.SetDestination(puntoAvvicinamento.position);
        inCammino = true;
    }

    void Update()
    {
        if (!seduto && !inSedersi && agente.enabled && agente.isOnNavMesh)
            anim.SetFloat(HashVelocita, agente.velocity.magnitude, 0.1f, Time.deltaTime);

        if (inCammino && agente.isOnNavMesh && !agente.pathPending &&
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

        rotFinale = puntoSeduta.rotation * Quaternion.Euler(0f, rotazioneExtraY, 0f);
        Quaternion r0 = transform.rotation;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(tempoRotazione, 0.01f);
            transform.rotation = Quaternion.Slerp(r0, rotFinale, t);
            yield return null;
        }

        agente.enabled = false;
        pInizio = transform.position;
        tSedersi = 0f;
        inSedersi = true;
        anim.SetTrigger(HashSiediti);
    }

    // Tiene il bacino sopra la seduta, qualunque animazione sia attiva
    void LateUpdate()
    {
        if (!inSedersi && !seduto) return;

        float s = transform.localScale.y;
        float yFinale = puntoSeduta.position.y + offsetAltezza * s;
        float w = 1f;

        if (inSedersi)
        {
            tSedersi += Time.deltaTime / Mathf.Max(durataSedersi, 0.01f);
            w = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(tSedersi));
        }

        float y = inSedersi ? Mathf.Lerp(pInizio.y, yFinale, w) : yFinale;
        transform.SetPositionAndRotation(new Vector3(pInizio.x, y, pInizio.z), rotFinale);

        Transform bacino = anim.GetBoneTransform(HumanBodyBones.Hips);
        if (bacino != null)
        {
            Vector3 bersaglio = puntoSeduta.position + (rotFinale * Vector3.forward) * bacinoAvanti * s;
            Vector3 d = bersaglio - bacino.position;
            d.y = 0f;
            transform.position += d * w;
        }

        if (Mathf.Abs(inclinazioneIndietro) > 0.01f)
        {
            float a = -inclinazioneIndietro * w;
            Vector3 asse = transform.right;
            Transform sp = anim.GetBoneTransform(HumanBodyBones.Spine);
            Transform ch = anim.GetBoneTransform(HumanBodyBones.Chest);
            if (sp != null) sp.rotation = Quaternion.AngleAxis(a * 0.5f, asse) * sp.rotation;
            if (ch != null) ch.rotation = Quaternion.AngleAxis(a * 0.5f, asse) * ch.rotation;
        }

        // Aiuto per far entrare la testa nel casco: stampa gli scarti in Console
        if (seduto && cascoA != null && cascoB != null && bacino != null && Time.frameCount % 60 == 0)
        {
            Transform testa = anim.GetBoneTransform(HumanBodyBones.Head);
            if (testa != null)
            {
                Vector3 centro = (cascoA.position + cascoB.position) * 0.5f;
                float distOra = testa.position.y - bacino.position.y;
                float distVoluta = centro.y - (puntoSeduta.position.y + altezzaBacinoSopraSeduta);
                float scalaSuggerita = s * distVoluta / Mathf.Max(distOra, 0.01f);
                Vector3 diff = testa.position - centro;
                Debug.Log("Testa-Casco: lato(X)=" + diff.x.ToString("F3") + " avanti(Z)=" + diff.z.ToString("F3")
                          + " altezza=" + diff.y.ToString("F3") + " | Scale suggerita=" + scalaSuggerita.ToString("F3"));
            }
        }

        if (inSedersi && tSedersi >= 1f)
        {
            inSedersi = false;
            seduto = true;
            onSeduto?.Invoke();
        }
    }
}