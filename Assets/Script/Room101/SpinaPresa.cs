using UnityEngine;
using UnityEngine.InputSystem;

public class SpinaPresa : MonoBehaviour
{
    public ColoreCavo colore;
    public Transform origineCavo;          // l'attacco del casco (limita la distanza)
    public float lunghezzaMax = 3f;
    public float distanzaPresa = 3f;       // da quanto lontano si puo' prendere
    public float distanzaInMano = 1f;
    public float distanzaAggancio = 0.25f; // quanto vicina alla presa per agganciarsi

    public static SpinaPresa inMano;
    PresaAttacco presa;
    Rigidbody rb;
    Collider[] cols;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
static void AzzeraStato() { inMano = null; }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        cols = GetComponentsInChildren<Collider>();
    }

    void Update()
{
    var mouse = Mouse.current;
    if (mouse == null) return;
    bool premuto = mouse.leftButton.wasPressedThisFrame;

    if (inMano == this)
    {
        MuoviInMano();
        if (premuto) Rilascia();
    }
    else if (inMano == null && premuto && Guardata()) Prendi();
}

    bool Guardata()
{
    Camera cam = Camera.main;
    if (cam == null) return false;

    int mask = ~0;
    int layerCavo = LayerMask.NameToLayer("CavoCollide");
    if (layerCavo >= 0) mask &= ~(1 << layerCavo);

    Ray r = new Ray(cam.transform.position, cam.transform.forward);
    RaycastHit[] colpi = Physics.RaycastAll(r, distanzaPresa, mask, QueryTriggerInteraction.Ignore);
    System.Array.Sort(colpi, (a, b) => a.distance.CompareTo(b.distance));

    foreach (var h in colpi)
    {
        // salta il giocatore (la camera e' figlia del Gamer)
        if (h.collider.transform.root == cam.transform.root) continue;
        return h.collider.GetComponentInParent<SpinaPresa>() == this;
    }
    return false;
}

    void Prendi()
    {
        Debug.Log("Prendi " + name + " rb=" + (rb != null));
        if (presa != null) { presa.Scollega(); presa = null; }
        inMano = this;
        rb.isKinematic = true;
        foreach (var c in cols) c.enabled = false;
    }

    void MuoviInMano()
    {
        Camera cam = Camera.main;
        Vector3 target = cam.transform.position + cam.transform.forward * distanzaInMano;
        target.y = Mathf.Max(target.y, 0.1f);
        if (origineCavo != null)
        {
            Vector3 o = target - origineCavo.position;
            float max = lunghezzaMax * 0.95f;
            if (o.magnitude > max) target = origineCavo.position + o.normalized * max;
        }
        transform.position = Vector3.Lerp(transform.position, target, 15f * Time.deltaTime);
    }

    void Rilascia()
    {
        inMano = null;
        foreach (var c in cols) c.enabled = true;

        PresaAttacco migliore = null;
        float dMin = distanzaAggancio;
        foreach (var p in FindObjectsByType<PresaAttacco>())
        {
            if (!p.Libera || p.colore != colore) continue;
            float d = Vector3.Distance(transform.position, p.PosMondo);
            if (d < dMin) { dMin = d; migliore = p; }
        }

        if (migliore != null)
        {
            rb.isKinematic = true;
            transform.SetPositionAndRotation(migliore.PosMondo, migliore.RotMondo);
            presa = migliore;
            presa.Collega(this);
        }
        else rb.isKinematic = false; // cade a terra
    }
}