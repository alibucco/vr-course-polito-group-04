using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class CavoCorda : MonoBehaviour
{
    [System.Serializable]
    public class PuntoPassaggio
    {
        public Transform punto;
        [Tooltip("Non più usato: il passacavo ora è un anello scorrevole")]
        public float posizione;
    }

    public Transform inizio;
    public Transform fine;
    public PuntoPassaggio[] passaggi;

    [Header("Corda")]
    public int segmenti = 50;
    public float lunghezza = 5f;
    public float gravita = 9.81f;
    public int iterazioni = 24;
    [Range(0.9f, 1f)] public float smorzamento = 0.985f;
    [Range(0f, 1f)] public float curvaturaMin = 0.85f;

    [Header("Collisioni")]
    public float quotaPavimento = 0.015f;
    [Range(0f, 1f)] public float attrito = 0.3f;
    public LayerMask collisioni;
    public float raggio = 0.02f;

    [Header("Grafica")]
    [Range(1, 6)] public int suddivisioni = 3;

    LineRenderer lr;
    Vector3[] pos, prev, liscia;
    int[] anello;
    float rest;
    SphereCollider sonda;
    readonly Collider[] buf = new Collider[16];

    void Awake()
    {
        lr = GetComponent<LineRenderer>();
        lr.useWorldSpace = true;
        segmenti = Mathf.Max(segmenti, 6);
        lr.positionCount = (segmenti - 1) * suddivisioni + 1;
        liscia = new Vector3[lr.positionCount];

        var go = new GameObject("SondaCavo");
        go.transform.SetParent(transform, false);
        go.layer = 2;
        sonda = go.AddComponent<SphereCollider>();
        sonda.isTrigger = true;
        sonda.radius = raggio;

        pos = new Vector3[segmenti];
        prev = new Vector3[segmenti];
        anello = new int[passaggi != null ? passaggi.Length : 0];
        Inizializza();
    }

        void Inizializza()
    {
        rest = lunghezza / (segmenti - 1);

        var guide = new System.Collections.Generic.List<Vector3> { inizio.position };
        if (passaggi != null)
            foreach (var p in passaggi) if (p.punto != null) guide.Add(p.punto.position);
        int ultimoAnello = guide.Count - 1;   // indice dell'ultimo passacavo (o dell'inizio se non ce ne sono)
        guide.Add(fine.position);

        // lunghezza del percorso casco -> ultimo passacavo
        float finoAnelli = 0f;
        for (int g = 0; g < ultimoAnello; g++)
            finoAnelli += Vector3.Distance(guide[g], guide[g + 1]);

        // particelle a passo "rest" lungo il percorso teso fino all'ultimo passacavo
        int m = Mathf.Clamp(Mathf.FloorToInt(finoAnelli / rest), 0, segmenti - 2);
        for (int i = 0; i <= m; i++)
            pos[i] = prev[i] = PuntoSu(guide, i * rest, ultimoAnello);

        // il cavo in eccesso sta dopo l'ultimo passacavo, verso la spina
        Vector3 da = pos[m];
        for (int i = m + 1; i < segmenti; i++)
        {
            float t = (i - m) / (float)(segmenti - 1 - m);
            pos[i] = prev[i] = Vector3.Lerp(da, fine.position, t);
        }
    }

    static Vector3 PuntoSu(System.Collections.Generic.List<Vector3> guide, float d, int ultimo)
    {
        float acc = 0f;
        for (int g = 0; g < ultimo; g++)
        {
            float l = Vector3.Distance(guide[g], guide[g + 1]);
            if (d <= acc + l || g == ultimo - 1)
                return Vector3.Lerp(guide[g], guide[g + 1], l > 0f ? Mathf.Clamp01((d - acc) / l) : 0f);
            acc += l;
        }
        return guide[0];
    }

    void LateUpdate()
    {
        if (inizio == null || fine == null) return;
        float dt = Mathf.Min(Time.deltaTime, 0.02f);
        int n = segmenti;

        pos[0] = prev[0] = inizio.position;
        pos[n - 1] = prev[n - 1] = fine.position;

        for (int i = 1; i < n - 1; i++)
        {
            Vector3 v = (pos[i] - prev[i]) * smorzamento;
            prev[i] = pos[i];
            pos[i] += v + Vector3.down * gravita * dt * dt;
        }

        for (int it = 0; it < iterazioni; it++)
        {
            Lunghezze();
            Curvatura();
            Anelli();
            Collisioni();
        }

        // gli anelli non devono accumulare velocità
        for (int j = 0; j < anello.Length; j++)
            if (anello[j] > 0) prev[anello[j]] = pos[anello[j]];

        Disegna();
    }

    void Lunghezze()
    {
        int n = segmenti;
        for (int i = 0; i < n - 1; i++)
        {
            Vector3 d = pos[i + 1] - pos[i];
            float m = d.magnitude;
            if (m <= rest || m < 1e-6f) continue;
            Vector3 c = d * ((m - rest) / m);
            float w0 = i == 0 ? 0f : 1f, w1 = i + 1 == n - 1 ? 0f : 1f;
            float s = w0 + w1;
            if (s == 0f) continue;
            pos[i] += c * (w0 / s);
            pos[i + 1] -= c * (w1 / s);
        }
    }

    void Curvatura()
    {
        int n = segmenti;
        float dMin = 2f * rest * curvaturaMin;
        for (int i = 0; i < n - 2; i++)
        {
            Vector3 d = pos[i + 2] - pos[i];
            float m = d.magnitude;
            if (m >= dMin || m == 0f) continue;
            Vector3 c = d * ((dMin - m) / m * 0.5f);
            if (i > 0) pos[i] -= c;
            if (i + 2 < n - 1) pos[i + 2] += c;
        }
    }

        void Anelli()
    {
        if (passaggi == null) return;
        int n = segmenti, minSeg = 1;
        for (int j = 0; j < passaggi.Length; j++)
        {
            var pt = passaggi[j].punto;
            if (pt == null) continue;
            int maxSeg = n - 3 - 2 * (passaggi.Length - 1 - j);
            if (maxSeg < minSeg) maxSeg = minSeg;

            Vector3 q = pt.position;
            int best = minSeg;
            float bt = 0f, bd = float.MaxValue;
            for (int i = minSeg; i <= maxSeg; i++)
            {
                Vector3 a = pos[i], ab = pos[i + 1] - a;
                float l2 = ab.sqrMagnitude;
                float t = l2 > 1e-8f ? Mathf.Clamp01(Vector3.Dot(q - a, ab) / l2) : 0f;
                float d = (a + ab * t - q).sqrMagnitude;
                if (d < bd) { bd = d; best = i; bt = t; }
            }

            Vector3 delta = q - (pos[best] + (pos[best + 1] - pos[best]) * bt);
            float w0 = 1f - bt, w1 = bt;
            float den = w0 * w0 + w1 * w1;
            pos[best] += delta * (w0 / den);
            pos[best + 1] += delta * (w1 / den);
            minSeg = best + 2;
        }
    }

    void Collisioni()
    {
        int n = segmenti;
        for (int i = 1; i < n - 1; i++)
        {
            if (pos[i].y < quotaPavimento)
            {
                pos[i].y = quotaPavimento;
                pos[i].x = Mathf.Lerp(pos[i].x, prev[i].x, attrito);
                pos[i].z = Mathf.Lerp(pos[i].z, prev[i].z, attrito);
            }
            if (collisioni.value == 0) continue;
            int c = Physics.OverlapSphereNonAlloc(pos[i], raggio, buf, collisioni, QueryTriggerInteraction.Ignore);
            for (int k = 0; k < c; k++)
            {
                if (Physics.ComputePenetration(sonda, pos[i], Quaternion.identity,
                    buf[k], buf[k].transform.position, buf[k].transform.rotation,
                    out Vector3 dir, out float dist))
                    pos[i] += dir * dist;
            }
        }
    }

    void Disegna()
    {
        int n = segmenti, idx = 0;
        for (int i = 0; i < n - 1; i++)
        {
            Vector3 p0 = pos[Mathf.Max(i - 1, 0)], p1 = pos[i], p2 = pos[i + 1], p3 = pos[Mathf.Min(i + 2, n - 1)];
            for (int s = 0; s < suddivisioni; s++)
                liscia[idx++] = CatmullRom(p0, p1, p2, p3, s / (float)suddivisioni);
        }
        liscia[idx] = pos[n - 1];
        lr.SetPositions(liscia);
    }

    static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float t2 = t * t, t3 = t2 * t;
        return 0.5f * ((2f * p1) + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
    }

    void OnDrawGizmosSelected()
    {
        if (passaggi == null) return;
        Gizmos.color = Color.yellow;
        foreach (var p in passaggi) if (p.punto != null) Gizmos.DrawWireSphere(p.punto.position, 0.04f);
    }
}