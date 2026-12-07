using System.Collections;
using UnityEngine;

public class TVKnobInteractable: MonoBehaviour, IScrollInteractable
{
    [SerializeField] private GameObject focusHighlight;

    [Header("Screen Feedback")]
    [SerializeField] private Renderer screenRenderer;
    [SerializeField] private Color flickerColor = Color.red;
    [SerializeField, Range(0.02f, 0.5f)]
    private float flickerDuration = 0.12f;
    [SerializeField, Range(0f, 1f)]
    private float baseColorBlend = 0.8f;
    [SerializeField] private float emissionIntensity = 3f;

    [Header("Rotation")]
    [SerializeField] private Vector3 localRotationAxis = Vector3.forward;
    [SerializeField] private float degreesPerStep = 20f;
    [SerializeField] private float rotationSpeed = 240f;
    [SerializeField] private int minimumStep = -4;
    [SerializeField] private int maximumStep = 4;

    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

    private Quaternion initialLocalRotation;
    private Quaternion targetLocalRotation;
    private Material screenMaterial;
    private Color startingBaseColor;
    private Color startingEmissionColor;
    private Coroutine flickerCoroutine;
    private int currentStep;

    private void Awake()
    {
        initialLocalRotation = transform.localRotation;
        targetLocalRotation = initialLocalRotation;

        if (focusHighlight != null)
        {
            focusHighlight.SetActive(false);
        }

        if (screenRenderer != null)
        {
            screenMaterial = screenRenderer.material;
            startingBaseColor = screenMaterial.GetColor(BaseColor);
            startingEmissionColor = screenMaterial.GetColor(EmissionColor);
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

        TriggerFlicker();
    }

    public void Interact()
    {
        Scroll(1f);
    }

    public void TriggerFlicker()
    {
        if (screenMaterial == null)
        {
            return;
        }

        if (flickerCoroutine != null)
        {
            StopCoroutine(flickerCoroutine);
        }

        flickerCoroutine = StartCoroutine(FlickerScreen());
    }

    private IEnumerator FlickerScreen()
    {
        screenMaterial.EnableKeyword("_EMISSION");

        screenMaterial.SetColor(
            BaseColor,
            Color.Lerp(startingBaseColor, flickerColor, baseColorBlend)
        );

        screenMaterial.SetColor(
            EmissionColor,
            flickerColor * emissionIntensity
        );

        yield return new WaitForSeconds(flickerDuration);

        screenMaterial.SetColor(BaseColor, startingBaseColor);
        screenMaterial.SetColor(EmissionColor, startingEmissionColor);

        flickerCoroutine = null;
    }
}
