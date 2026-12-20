using UnityEngine;
using UnityEngine.InputSystem;

public class PolaroidInspectInteractable : MonoBehaviour, IClickInteractable
{
    [Header("References")]
    [SerializeField] private GameObject focusHighlight;
    [SerializeField] private Transform inspectionTarget;
    [SerializeField] private GameObject reportPanel;

    [Header("Inspection movement")]
    [SerializeField] private float transitionSpeed = 6f;
    [SerializeField] private float inspectionScaleMultiplier = 1.6f;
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

        if (focusHighlight != null)
            focusHighlight.SetActive(false);
            reportPanel.SetActive(false);
    }

    private void Update()
    {
        float t = 1f - Mathf.Exp(-transitionSpeed * Time.deltaTime);

        Vector3 targetPosition = isInspecting
            ? inspectionTarget.position
            : startPosition;

        Quaternion targetRotation = isInspecting
            ? inspectionTarget.rotation * Quaternion.Euler(inspectionRotationOffset)
            : startRotation;

        Vector3 targetScale = isInspecting
            ? startScale * inspectionScaleMultiplier
            : startScale;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            t
        );

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            t
        );

        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            t
        );

        if (isInspecting &&
            Keyboard.current != null &&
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
        reportPanel.SetActive(true);

        if (focusHighlight != null)
            focusHighlight.SetActive(false);
    }

    public void SetFocused(bool isFocused)
    {
        if (focusHighlight != null && !isInspecting)
            focusHighlight.SetActive(isFocused);
    }

    private void CloseInspection()
    {
        isInspecting = false;
        reportPanel.SetActive(false);
    }
}