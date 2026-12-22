using UnityEngine;
using UnityEngine.Events;

public enum ColoreCavo { Rosso, Blu }

public class PresaAttacco : MonoBehaviour
{
    public ColoreCavo colore;
    [Header("Posa della spina quando e' inserita (rispetto all'attacco)")]
    public Vector3 posizioneLocale;
    public Vector3 rotazioneLocale;
    public SpinaPresa spinaDiTest;    // solo per tarare la posa

    public UnityEvent onCollegata;
    public UnityEvent onScollegata;

    [HideInInspector] public SpinaPresa spinaCollegata;

    public bool Libera => spinaCollegata == null;
    public Vector3 PosMondo => transform.TransformPoint(posizioneLocale);
    public Quaternion RotMondo => transform.rotation * Quaternion.Euler(rotazioneLocale);

    public void Collega(SpinaPresa s) { spinaCollegata = s; onCollegata?.Invoke(); }
    public void Scollega() { spinaCollegata = null; onScollegata?.Invoke(); }

    [ContextMenu("Salva posa dalla spina di test")]
    void SalvaPosa()
    {
        if (spinaDiTest == null) return;
        posizioneLocale = transform.InverseTransformPoint(spinaDiTest.transform.position);
        rotazioneLocale = (Quaternion.Inverse(transform.rotation) * spinaDiTest.transform.rotation).eulerAngles;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = colore == ColoreCavo.Rosso ? Color.red : Color.blue;
        Gizmos.DrawWireSphere(PosMondo, 0.02f);
    }
}