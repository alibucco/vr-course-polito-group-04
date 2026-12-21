using System.Collections;
using UnityEngine;

public class MemoryHoleInteractable : MonoBehaviour, IClickInteractable
{
    [Header("References")]
    [SerializeField] private Transform insertionPoint;
    [SerializeField] private GameObject focusHighlight;
    [SerializeField] private GameObject readyIndicator;
    [SerializeField] private MemoryHoleLeverInteractable incinerationLever;
    [SerializeField] private MemoryHoleHatch hatch;

    [Header("Temporary destruction")]
    [SerializeField] private float destructionDelay = 0.75f;

    private EvidenceCarryController carryController;
    private InspectableInteractable insertedEvidence;
    private bool isIncinerating;

    private void Awake()
    {
        carryController = EvidenceCarryController.Instance;
        SetActiveIfAssigned(focusHighlight, false);
        SetActiveIfAssigned(readyIndicator, false);
        incinerationLever?.SetReady(false);
    }

    private void Update()
    {
        carryController ??= EvidenceCarryController.Instance;

        bool isReadyToReceive = insertedEvidence == null &&
            carryController != null && carryController.HasCarriedEvidence;

        SetActiveIfAssigned(readyIndicator, isReadyToReceive);
    }

    public void Interact()
    {
        if (insertedEvidence != null || carryController == null)
            return;

        if (carryController.TryInsertEvidence(insertionPoint,
                out InspectableInteractable evidence))
        {
            insertedEvidence = evidence;
            SetActiveIfAssigned(focusHighlight, false);
            SetActiveIfAssigned(readyIndicator, false);
            StartCoroutine(IncinerateAfterInsertion());
        }
    }

    public void SetFocused(bool isFocused)
    {
        bool canInsert = insertedEvidence == null &&
            carryController != null && carryController.HasCarriedEvidence;

        SetActiveIfAssigned(focusHighlight, isFocused && canInsert);
    }

    public void BeginIncineration()
    {
        if (insertedEvidence == null || isIncinerating)
            return;

        isIncinerating = true;
        incinerationLever?.SetReady(false);
        StartCoroutine(CloseThenDestroyEvidence());
    }

    public void CompleteIncineration()
    {
        if (insertedEvidence != null)
            insertedEvidence.gameObject.SetActive(false);

        insertedEvidence = null;
        isIncinerating = false;
    }

    private IEnumerator CloseThenDestroyEvidence()
    {
        if (hatch != null)
        {
            hatch.Close();
            yield return new WaitUntil(() => hatch.IsClosed);
        }

        yield return new WaitForSeconds(destructionDelay);
        CompleteIncineration();
        hatch?.Open();
        incinerationLever?.ResetLever();
    }

    private IEnumerator IncinerateAfterInsertion()
    {
        while (insertedEvidence != null && insertedEvidence.IsMovingToMemoryHole)
        {
            if (Vector3.Distance(insertedEvidence.transform.position, insertionPoint.position) < 0.15f)
                break;

            yield return null;
        }

        if (insertedEvidence != null && !isIncinerating)
        {
            insertedEvidence.gameObject.SetActive(false);

            if (incinerationLever != null)
            {
                incinerationLever.PullAutomatically();
                yield return new WaitUntil(() => incinerationLever.IsFullyPulled);
            }

            BeginIncineration();
        }
    }

    private static void SetActiveIfAssigned(GameObject target, bool value)
    {
        if (target != null)
            target.SetActive(value);
    }
}
