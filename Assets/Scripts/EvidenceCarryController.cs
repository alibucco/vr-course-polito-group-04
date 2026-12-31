using UnityEngine;

public class EvidenceCarryController : MonoBehaviour
{
    public static EvidenceCarryController Instance { get; private set; }

    [Header("Carry view")]
    [SerializeField] private Transform carryAnchor;

    [Header("Drop")]
    [SerializeField] private float dropDistance = 0.8f;
    [SerializeField] private float dropHeight = 0.15f;

    public InspectableInteractable CarriedEvidence { get; private set; }
    public bool HasCarriedEvidence => CarriedEvidence != null;
    public Transform CarryAnchor => carryAnchor;

    private void Awake()
    {
        Instance = this;

        Debug.Log($"[CarryController] Initialized: {gameObject.name}" + $" | ID: {GetEntityId()}");
    }

    public bool CollectEvidence(InspectableInteractable evidence)
    {
        Debug.Log($"[Carry] Trying to collect: {evidence?.name}");
    
        if (evidence == null)
        {
            Debug.LogWarning("[Carry] Evidence is null");
            return false;
        }
    
        if (HasCarriedEvidence)
        {
            Debug.LogWarning(
                $"[Carry] Already carrying: {CarriedEvidence.name}"
            );
            return false;
        }
    
        CarriedEvidence = evidence;
        evidence.BeginCarry();
    
        Debug.Log($"[Carry] Collected: {evidence.name}" + $" | Controller ID: {GetEntityId()}");
        
        return true;
    }


    public void DropCarriedEvidence()
    {
        Debug.LogWarning("[Carry] DropCarriedEvidence called");
        if (!HasCarriedEvidence)
            return;

        Camera playerCamera = Camera.main;
        if (playerCamera == null)
            return;

        Vector3 dropPosition = playerCamera.transform.position +
            playerCamera.transform.forward * dropDistance +
            Vector3.up * dropHeight;

        CarriedEvidence.DropAt(dropPosition);
        CarriedEvidence = null;
    }

    public bool TryInsertEvidence(Transform insertionPoint,
        out InspectableInteractable insertedEvidence)
    {
        Debug.Log("[Carry] TryInsertEvidence called");
        insertedEvidence = CarriedEvidence;

        if (insertedEvidence == null || insertionPoint == null)
            return false;

        insertedEvidence.PlaceInMemoryHole(insertionPoint);
        CarriedEvidence = null;
        return true;
    }
}
