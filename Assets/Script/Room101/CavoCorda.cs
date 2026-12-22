using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PuntoPassaggio
{
    public Transform punto;
    [Range(0.02f, 0.9f)] public float posizione = 0.1f; // serve solo per l'ordine e per l'indice del punto
}

[RequireComponent(typeof(LineRenderer))]
public class CavoCorda : MonoBehaviour
{
    [Header("Estremi")]
    public Transform inizio;
    public Transform fine;

    [Header("Punti di passaggio, in ordine dal casco alla spina")]
    public PuntoPassaggio[] passaggi;

    [Header("Corda")]
    public int segmenti = 30;
    public float lunghezza = 5f;                 // lunghezza massima
    [Range(1f, 2f)] public float lassita = 1.2f; // 1 = teso, 1.2 = 20% di gioco
    public float gravita = 9.81f;
    public int iterazioni = 16;
    [Range(0.9f, 1f)] public float smorzamento = 0.985f;
    public float quotaPavimento = 0.015f;
    [Range(0f, 1f)] public float attrito = 0.3f;
    [Range(0.5f, 1f)] public float curvaturaMin = 0.7f;

    [Header("Collisioni")]
    public LayerMask collisioni;
    public float raggio = 0.015f;

    LineRenderer lr;
    Vector3[] pos, prec;
    float[] rest;
    int[] pinI;
    Transform[] pinT;
    Vector3[] pinP;
    SphereCollider sonda;
    readonly Collider[] buf = new Collider[8];

    void Awake()
    {
        lr = GetComponent<LineRenderer>();
        lr.useWorldSpace = true;
        lr.positionCount = segmenti;
        pos = new Vector3[segmenti];
        prec = new Vector3[segmenti];
        rest = new float[segmenti - 1];

        var li = new List<int> { 0 };
        var lt = new List<Transform> { inizio };
        if (passaggi != null)
        {
            var tmp = new List<KeyValuePair<int, Transform>>();
            foreach (var p in passaggi)
                if (p.punto != null)
                    tmp.Add(new KeyValuePair<int, Transform>(
                        Mathf.Clamp(Mathf.RoundToInt(p.posizione * (segmenti - 1)), 1, segmenti - 2), p.punto));
            tmp.Sort((a, b) => a.Key.CompareTo(b.Key));
            foreach (var kv in tmp)
                if (kv.Key > li[li.Count - 1]) { li.Add(kv.Key); lt.Add(kv.Value); }
        }
        li.Add(segmenti - 1);
        lt.Add(fine);
        pinI = li.ToArray();
        pinT = lt.ToArray();
        pinP = new Vector3[pinI.Length];

        var g = new GameObject("SondaCavo");
        g.transform.SetParent(transform, false);
        sonda = g.AddComponent<SphereCollider>();
        sonda.radius = raggio;
        sonda.isTrigger = true;

        AggiornaLunghezze();
        for (int s = 0; s < pinI.Length - 1; s++)
        {
            int a = pinI[s], b = pinI[s + 1];
            for (int i = a; i <= b; i++)
            {
                float t = (b == a) ? 0 : (i - a) / (float)(b - a);
                pos[i] = prec[i] = Vector3.Lerp(pinP[s], pinP[s + 1], t);
            }
        }
    }

    bool Fisso(int i)
    {
        for (int k = 0; k < pinI.Length; k++) if (pinI[k] == i) return true;
        return false;
    }

    void AggiornaLunghezze()
    {
        for (int k = 0; k < pinI.Length; k++) pinP[k] = pinT[k].position;

        float tot = 0f;
        for (int s = 0; s < pinI.Length - 1; s++)
            tot += Vector3.Distance(pinP[s], pinP[s + 1]) * lassita;
        float scala = tot > lunghezza ? lunghezza / tot : 1f;

        for (int s = 0; s < pinI.Length - 1; s++)
        {
            int a = pinI[s], b = pinI[s + 1];
            float L = Vector3.Distance(pinP[s], pinP[s + 1]) * lassita * scala;
            float seg = Mathf.Max(L / (b - a), 0.002f);
            for (int i = a; i < b; i++) rest[i] = seg;
        }
    }

    void Fissa()
    {
        for (int k = 0; k < pinI.Length; k++) pos[pinI[k]] = pinP[k];
    }

    void LateUpdate()
    {
        float dt = Mathf.Min(Time.deltaTime, 0.02f);
        int n = segmenti;
        AggiornaLunghezze();

        for (int i = 1; i < n - 1; i++)
        {
            if (Fisso(i)) continue;
            Vector3 vel = (pos[i] - prec[i]) * smorzamento;
            prec[i] = pos[i];
            pos[i] += vel + Vector3.down * gravita * dt * dt;
        }

        for (int k = 0; k < iterazioni; k++)
        {
            Fissa();
            for (int i = 0; i < n - 1; i++)
            {
                bool fa = Fisso(i), fb = Fisso(i + 1);
                if (fa && fb) continue;
                Vector3 d = pos[i + 1] - pos[i];
                float dist = d.magnitude;
                if (dist <= rest[i] || dist < 1e-5f) continue;
                Vector3 corr = d * ((dist - rest[i]) / dist);
                if (fa) pos[i + 1] -= corr;
                else if (fb) pos[i] += corr;
                else { pos[i] += corr * 0.5f; pos[i + 1] -= corr * 0.5f; }
            }

            for (int i = 0; i < n - 2; i++)
            {
                bool fa = Fisso(i), fb = Fisso(i + 2);
                if (fa && fb) continue;
                float dMin = (rest[i] + rest[i + 1]) * curvaturaMin;
                Vector3 d = pos[i + 2] - pos[i];
                float dist = d.magnitude;
                if (dist >= dMin || dist < 1e-5f) continue;
                Vector3 push = d * ((dMin - dist) / dist);
                if (fa) pos[i + 2] += push;
                else if (fb) pos[i] -= push;
                else { pos[i] -= push * 0.5f; pos[i + 2] += push * 0.5f; }
            }
            Collisioni();
        }
        Fissa();
        lr.SetPositions(pos);
    }

    void Collisioni()
    {
        for (int i = 1; i < segmenti - 1; i++)
        {
            if (Fisso(i)) continue;
            if (pos[i].y < quotaPavimento)
            {
                pos[i].y = quotaPavimento;
                prec[i].x = Mathf.Lerp(prec[i].x, pos[i].x, attrito);
                prec[i].z = Mathf.Lerp(prec[i].z, pos[i].z, attrito);
                prec[i].y = pos[i].y;
            }
            int c = Physics.OverlapSphereNonAlloc(pos[i], raggio, buf, collisioni, QueryTriggerInteraction.Ignore);
            for (int j = 0; j < c; j++)
            {
                if (Physics.ComputePenetration(sonda, pos[i], Quaternion.identity,
                    buf[j], buf[j].transform.position, buf[j].transform.rotation,
                    out Vector3 dir, out float dist))
                    pos[i] += dir * (dist + 0.001f);
            }
        }
    }

    void OnDrawGizmos()
    {
        if (passaggi == null) return;
        Gizmos.color = Color.yellow;
        foreach (var p in passaggi)
            if (p.punto != null) Gizmos.DrawWireSphere(p.punto.position, 0.05f);
    }
}