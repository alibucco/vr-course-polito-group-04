using UnityEngine;

public class TVKnobInteractable: MonoBehaviour, IScrollInteractable
{
    [SerializeField] private GameObject focusHighlight;

    [Header("Rotation")]
    [SerializeField] private Vector3 localRotationAxis = Vector3.forward;
    [SerializeField] private float degreesPerStep = 20f;
    [SerializeField] private float rotationSpeed = 240f;
    [SerializeField] private int minimumStep = -4;
    [SerializeField] private int maximumStep = 4;

    private Quaternion initialLocalRotation;
    private Quaternion targetLocalRotation;
    private int currentStep;

    private void Awake()
    {
        initialLocalRotation = transform.localRotation;
        targetLocalRotation = initialLocalRotation;

        if (focusHighlight != null)
        {
            focusHighlight.SetActive(false);
        }
    }

    private void Update()
    {
        transform.localRotation = Quaternion.RotateTowards(
            transform.localRotation,
            targetLocalRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    public void SetFocused(bool isFocused)
    {
        if (focusHighlight != null)
        {
            focusHighlight.SetActive(isFocused);
        }
    }

    public void Scroll(float direction)
    {
        int requestedStep = currentStep + (direction > 0f ? 1: -1);
        currentStep = Mathf.Clamp(requestedStep, minimumStep, maximumStep);

        targetLocalRotation = initialLocalRotation * Quaternion.AngleAxis(
            currentStep * degreesPerStep,
            localRotationAxis.normalized
        );
    }

    public void Interact()
    {
        Scroll(1f);
    }
}
