using UnityEngine;

[RequireComponent(typeof(Animator))]
public class CollidersCavoNpc : MonoBehaviour
{
    public string nomeLayer = "CavoCollide";
    public float raggioBusto = 0.12f;
    public float raggioBraccio = 0.045f;
    public float raggioGamba = 0.07f;
    public float raggioTesta = 0.11f;

    void Start()
    {
        var a = GetComponent<Animator>();
        Segmento(a, HumanBodyBones.Hips, HumanBodyBones.Spine, raggioBusto);
        Segmento(a, HumanBodyBones.Spine, HumanBodyBones.Chest, raggioBusto);
        Segmento(a, HumanBodyBones.Chest, HumanBodyBones.Neck, raggioBusto);
        Segmento(a, HumanBodyBones.Neck, HumanBodyBones.Head, 0.05f);
        Segmento(a, HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, raggioBraccio);
        Segmento(a, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, raggioBraccio);
        Segmento(a, HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, raggioBraccio);
        Segmento(a, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, raggioBraccio);
        Segmento(a, HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, raggioGamba);
        Segmento(a, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, raggioGamba);
        Segmento(a, HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, raggioGamba);
        Segmento(a, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, raggioGamba);

        Transform testa = a.GetBoneTransform(HumanBodyBones.Head);
        if (testa != null)
        {
            var go = Nuovo("CollCavo_Testa", testa);
            var sf = go.AddComponent<SphereCollider>();
            float sc = Mathf.Max(testa.lossyScale.y, 0.0001f);
            go.transform.position = testa.position + transform.up * 0.10f * transform.localScale.y;
            sf.radius = raggioTesta * transform.localScale.y / sc;
        }
    }

    void Segmento(Animator a, HumanBodyBones da, HumanBodyBones verso, float raggio)
    {
        Transform t0 = a.GetBoneTransform(da), t1 = a.GetBoneTransform(verso);
        if (t0 == null || t1 == null) return;

        var go = Nuovo("CollCavo_" + da, t0);
        Vector3 dir = t1.position - t0.position;
        go.transform.position = (t0.position + t1.position) * 0.5f;
        go.transform.rotation = Quaternion.FromToRotation(Vector3.up, dir.normalized);

        float sc = Mathf.Max(t0.lossyScale.y, 0.0001f);
        float s = transform.localScale.y;
        var c = go.AddComponent<CapsuleCollider>();
        c.direction = 1;
        c.radius = raggio * s / sc;
        c.height = (dir.magnitude + 2f * raggio * s) / sc;
    }

    GameObject Nuovo(string nome, Transform genitore)
    {
        var go = new GameObject(nome);
        go.transform.SetParent(genitore, false);
        int l = LayerMask.NameToLayer(nomeLayer);
        if (l >= 0) go.layer = l;
        return go;
    }
}