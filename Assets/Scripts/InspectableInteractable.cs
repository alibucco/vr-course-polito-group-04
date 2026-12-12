using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Generic click-to-inspect interaction for evidence objects.
/// Each object can supply its own mesh-shaped highlight, presentation text,
/// and visual tuning while sharing the same interaction behaviour.
/// </summary>
public class InspectableInteractable : MonoBehaviour, IClickInteractable
{
    [Header("References")]
    [SerializeField] private GameObject focusHighlight;
    [SerializeField] private GameObject focusPrompt;
    [SerializeField] private Transform inspectionTarget;
    [SerializeField] private GameObject reportPanel;
    [SerializeField] private TMP_Text reportText;

    [Header("Report content")]
    [TextArea(4, 12)]
    [SerializeField] private string reportContent;

    [Header("Inspection movement")]
    [SerializeField] private float transitionSpeed = 6f;
    [SerializeField] private float inspectionScaleMultiplier = 1.6f;
    [SerializeField] private Vector3 inspectionPositionOffset;
    [SerializeField] private Vector3 inspectionRotationOffset;

    private bool isInspecting;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private Vector3 startScale;

    private void Awake()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
        startScale = transform.localScale;

        SetActiveIfAssigned(focusHighlight, false);
        SetActiveIfAssigned(focusPrompt, false);
        SetActiveIfAssigned(reportPanel, false);
    }

    private void Update()
    {
        float t = 1f - Mathf.Exp(-transitionSpeed * Time.deltaTime);

        Vector3 targetPosition = isInspecting && inspectionTarget != null
            ? inspectionTarget.TransformPoint(inspectionPositionOffset)
            : startPosition;

        Quaternion targetRotation = isInspecting && inspectionTarget != null
            ? inspectionTarget.rotation * Quaternion.Euler(inspectionRotationOffset)
            : startRotation;

        Vector3 targetScale = isInspecting
            ? startScale * inspectionScaleMultiplier
            : startScale;

        transform.position = Vector3.Lerp(transform.position, targetPosition, t);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, t);
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, t);

        if (isInspecting && Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseInspection();
        }
    }

    public void Interact()
    {
        if (isInspecting)
        {
            CloseInspection();
            return;
        }

        isInspecting = true;
        SetActiveIfAssigned(focusHighlight, false);
        SetActiveIfAssigned(focusPrompt, false);

        if (reportText != null)
            reportText.text = reportContent;

        SetActiveIfAssigned(reportPanel, true);
    }

    public void SetFocused(bool isFocused)
    {
        if (isInspecting)
            return;

        SetActiveIfAssigned(focusHighlight, isFocused);
        SetActiveIfAssigned(focusPrompt, isFocused);
    }

    private void CloseInspection()
    {
        isInspecting = false;
        SetActiveIfAssigned(reportPanel, false);
        SetActiveIfAssigned(focusPrompt, false);
    }

    private static void SetActiveIfAssigned(GameObject target, bool value)
    {
        if (target != null)
            target.SetActive(value);
    }
}
