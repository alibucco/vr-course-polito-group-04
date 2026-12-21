
using System.Collections;
using UnityEngine;

public class MemoryHoleInteractable : MonoBehaviour, IClickInteractable
{
    [Header("References")]
    [SerializeField] private Transform insertionPoint;
    [SerializeField] private GameObject focusHighlight;
    [SerializeField] private GameObject readyIndicator;
    [SerializeField] private Animator animator;

    private EvidenceCarryController carryController;
    private InspectableInteractable insertedEvidence;
    private bool isIncinerating;

    private const string IdleState = "Base Layer.MH_idle";
    private const string ActivateTrigger = "Activate";

    private void Awake()
    {
        carryController = EvidenceCarryController.Instance;

        if (animator == null)
            animator = GetComponent<Animator>();

        SetActiveIfAssigned(focusHighlight, false);
        SetActiveIfAssigned(readyIndicator, false);
    }

    private void Update()
    {
        carryController ??= EvidenceCarryController.Instance;

        SetActiveIfAssigned(readyIndicator, CanInsertEvidence());
    }

    private bool IsAnimatorIdle()
    {
        return animator != null &&
               animator.isActiveAndEnabled &&
               !animator.IsInTransition(0) &&
               animator.GetCurrentAnimatorStateInfo(0)
                   .IsName(IdleState);
    }

    private bool CanInsertEvidence()
    {
        return !isIncinerating &&
               insertedEvidence == null &&
               carryController != null &&
               carryController.HasCarriedEvidence &&
               insertionPoint != null &&
               IsAnimatorIdle();
    }

    public void Interact()
    {
        if (!CanInsertEvidence())
            return;

        if (carryController.TryInsertEvidence(
                insertionPoint,
                out InspectableInteractable evidence))
        {
            insertedEvidence = evidence;

            SetActiveIfAssigned(focusHighlight, false);
            SetActiveIfAssigned(readyIndicator, false);

            BeginIncineration();
        }
    }

    public void SetFocused(bool isFocused)
    {
        SetActiveIfAssigned(
            focusHighlight,
            isFocused && CanInsertEvidence()
        );
    }

    public void BeginIncineration()
    {
        if (insertedEvidence == null || isIncinerating)
            return;

        isIncinerating = true;

        StartCoroutine(IncinerationSequence());
    }

    private IEnumerator IncinerationSequence()
    {
        // Wait until the evidence approaches the insertion point
        while (insertedEvidence != null &&
               insertedEvidence.IsMovingToMemoryHole)
        {
            if (Vector3.Distance(
                    insertedEvidence.transform.position,
                    insertionPoint.position) < 0.15f)
            {
                break;
            }

            yield return null;
        }

        if (insertedEvidence == null)
        {
            isIncinerating = false;
            yield break;
        }

        // Start the Animator state machine
        animator.ResetTrigger(ActivateTrigger);
        animator.SetTrigger(ActivateTrigger);

        // Wait until the Animator leaves Idle
        yield return new WaitUntil(() => !IsAnimatorIdle());

        // Wait until the entire sequence is completed
        yield return new WaitUntil(() => IsAnimatorIdle());

        CompleteIncineration();
    }

    // Called by an Animation Event
    public void HideInsertedEvidence()
    {
        if (isIncinerating && insertedEvidence != null)
        {
            insertedEvidence.gameObject.SetActive(false);
        }
    }

    public void CompleteIncineration()
    {
        HideInsertedEvidence();

        insertedEvidence = null;
        isIncinerating = false;

        animator.ResetTrigger(ActivateTrigger);
    }

    private static void SetActiveIfAssigned(
        GameObject target, bool value)
    {
        if (target != null)
            target.SetActive(value);
    }
}
