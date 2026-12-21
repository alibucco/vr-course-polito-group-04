using UnityEngine;
using System.Collections;

public class MemoryHoleLeverInteractable : MonoBehaviour, IClickInteractable
{
    [SerializeField] private MemoryHoleInteractable memoryHole;
    [SerializeField] private GameObject focusHighlight;
    [SerializeField] private Transform leverVisual;
    [SerializeField] private Vector3 pulledRotationEuler = new Vector3(45f, 0f, 0f);
    [SerializeField] private float rotationSpeed = 180f;
    [SerializeField] private float returnRotationSpeed = 90f;

    private bool isReady;
    private bool isPulled;
    private Quaternion restingRotation;
    private Quaternion pulledRotation;

    public bool IsFullyPulled => isPulled &&
        Quaternion.Angle(leverVisual.localRotation, pulledRotation) < 0.5f;

    private void Awake()
    {
        if (leverVisual == null)
            leverVisual = transform;

        restingRotation = leverVisual.localRotation;
        pulledRotation = restingRotation * Quaternion.Euler(pulledRotationEuler);
        SetActiveIfAssigned(focusHighlight, false);
    }

    private void Update()
    {
        Quaternion targetRotation = isPulled
            ? pulledRotation
            : restingRotation;

        float speed = isPulled ? rotationSpeed : returnRotationSpeed;

        leverVisual.localRotation = Quaternion.RotateTowards(
            leverVisual.localRotation,
            targetRotation,
            speed * Time.deltaTime
        );
    }

    public void SetReady(bool value)
    {
        isReady = value;

        if (isReady)
            isPulled = false;

        if (!isReady)
            SetActiveIfAssigned(focusHighlight, false);
    }

    public void ResetLever()
    {
        isPulled = false;
    }

    public void PullAutomatically()
    {
        isReady = false;
        isPulled = true;
        SetActiveIfAssigned(focusHighlight, false);
    }

    public void Interact()
    {
        if (!isReady || isPulled)
            return;

        isPulled = true;
        StartCoroutine(BeginIncinerationWhenPulled());
    }

    public void SetFocused(bool isFocused)
    {
        SetActiveIfAssigned(focusHighlight, isFocused && isReady && !isPulled);
    }

    private static void SetActiveIfAssigned(GameObject target, bool value)
    {
        if (target != null)
            target.SetActive(value);
    }

    private IEnumerator BeginIncinerationWhenPulled()
    {
        yield return new WaitUntil(() =>
            Quaternion.Angle(leverVisual.localRotation, pulledRotation) < 0.5f);

        memoryHole?.BeginIncineration();
    }
}
