using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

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

    [Header("Inspection choice prompt")]
    [TextArea(2, 4)]
    [SerializeField] private string inspectionChoicePrompt =
        "<color=#FF4040><b>[E]</b> CONFISCATE FOR DISPOSAL</color>\n" +
        "<color=#A52A36><b>[ESC]</b> LEAVE EVIDENCE</color>";

    [Header("Inspection movement")]
    [SerializeField] private float transitionSpeed = 6f;
    [SerializeField] private float inspectionScaleMultiplier = 1.6f;
    [SerializeField] private Vector3 inspectionPositionOffset;
    [SerializeField] private Vector3 inspectionRotationOffset;

    [Header("Carried view")]
    [SerializeField] private Vector3 carryPositionOffset;
    [SerializeField] private Vector3 carryRotationOffset = new Vector3(15f, -25f, 0f);
    [SerializeField] private float carryScaleMultiplier = 1f;

    [Header("Drop")]
    [SerializeField] private float dropDistance = 0.8f;
    [SerializeField] private float dropHeight = 0.15f;

    [Header("Memory Hole insertion")]
    [SerializeField] private float insertionSpeed = 5f;
    [SerializeField] private Vector3 insertionPositionOffset;
    [SerializeField] private Vector3 insertionRotationOffset;

    [Header("Visibility")]
    [SerializeField] private bool requiresLineOfSight = false;

    [Header("Audio")]
    [SerializeField] private AudioSource evidenceAudioSource;
    [Tooltip("Suono quando clicchi l'oggetto per prenderlo e ispezionarlo")]
    [SerializeField] private AudioClip inspectSound;
    [Tooltip("(Opzionale) Suono quando premi [E] per confiscarlo")]
    [SerializeField] private AudioClip carrySound;
    [Tooltip("Suono riprodotto quando l'oggetto tocca terra dopo essere stato lasciato")]
    [SerializeField] private AudioClip dropSound;
    [SerializeField] private float minImpactSpeed = 0.3f;

    private bool isInspecting;
    private bool isCarried;
    private bool isInserting;
    private bool waitingForDropImpact;
    public bool RequiresLineOfSight => requiresLineOfSight;
    private Vector3 startScale;
    private Vector3 startWorldScale;
    private Rigidbody physicsBody;
    private Collider[] evidenceColliders;
    private EvidenceCarryController carryController => EvidenceCarryController.Instance;
    private Transform insertionPoint;

    public bool IsMovingToMemoryHole => isInserting;

    private void Awake()
    {
        startScale = transform.localScale;
        startWorldScale = transform.lossyScale;
        physicsBody = GetComponent<Rigidbody>();
        evidenceColliders = GetComponentsInChildren<Collider>(true);

        if (evidenceAudioSource == null)
        {
            evidenceAudioSource = GetComponentInChildren<AudioSource>();
        }

        // Evidence remains in its authored location until the player chooses
        // to drop it. The mattress reveal explicitly releases the book later.
        if (physicsBody != null)
        {
            if (!physicsBody.isKinematic)
            {
                physicsBody.linearVelocity = Vector3.zero;
                physicsBody.angularVelocity = Vector3.zero;
                physicsBody.isKinematic = true;
            }
        }

        SetActiveIfAssigned(focusHighlight, false);
        SetActiveIfAssigned(focusPrompt, false);
        SetActiveIfAssigned(reportPanel, false);
    }

    private void Update()
    {
        if (isInserting)
        {
            MoveToMemoryHole();
            return;
        }

        if (isCarried)
        {
            if (Keyboard.current != null &&
                Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (carryController != null)
                    carryController.DropCarriedEvidence();
            }

            return;
        }

        if (!isInspecting)
            return;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            CollectForIncineration();
        }
        else if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            DropAtPlayer();
        }
    }

    private void LateUpdate()
    {
        if (isInserting)
            return;

        if (isCarried)
        {
            MoveToCarryView();
        }
        else if (isInspecting)
        {
            MoveToInspectionView();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!waitingForDropImpact || isInspecting || isCarried || isInserting)
            return;

        if (collision.relativeVelocity.magnitude < minImpactSpeed)
            return;

        waitingForDropImpact = false;
        PlayEvidenceSound(dropSound);
    }

    public void Interact()
    {
        if (isInspecting || isCarried || isInserting)
            return;

        waitingForDropImpact = false;

        if (physicsBody != null)
        {
            if (!physicsBody.isKinematic)
            {
                physicsBody.linearVelocity = Vector3.zero;
                physicsBody.angularVelocity = Vector3.zero;
                physicsBody.isKinematic = true;
            }
        }

        isInspecting = true;

        SetEvidenceColliders(false);
        SetActiveIfAssigned(focusHighlight, false);
        SetActiveIfAssigned(focusPrompt, false);

        if (reportText != null)
            reportText.text = reportContent + "\n\n" + inspectionChoicePrompt;

        SetActiveIfAssigned(reportPanel, true);

        PlayEvidenceSound(inspectSound);
    }

    public void SetFocused(bool isFocused)
    {
        if (isInspecting || isCarried || isInserting)
            return;

        SetActiveIfAssigned(focusHighlight, isFocused);
        SetActiveIfAssigned(focusPrompt, isFocused);

        if (isFocused)
        {
            if (reportText != null)
                reportText.text = reportContent;

            SetActiveIfAssigned(reportPanel, true);
        }
        else
        {
            SetActiveIfAssigned(reportPanel, false);
        }
    }

    public void BeginCarry()
    {
        isInspecting = false;
        isCarried = true;
        isInserting = false;
        waitingForDropImpact = false;

        SetActiveIfAssigned(reportPanel, false);
        SetActiveIfAssigned(focusHighlight, false);
        SetActiveIfAssigned(focusPrompt, false);

        if (physicsBody != null)
            physicsBody.isKinematic = true;

        SetEvidenceColliders(false);
        MoveToCarryView();

        PlayEvidenceSound(carrySound);
    }

    public void DropAt(Vector3 worldPosition)
    {
        isInspecting = false;
        isCarried = false;
        isInserting = false;
        insertionPoint = null;

        transform.SetParent(null, true);
        transform.position = worldPosition;
        transform.localScale = startWorldScale;
        SetEvidenceColliders(true);

        SetActiveIfAssigned(reportPanel, false);
        SetActiveIfAssigned(focusHighlight, false);
        SetActiveIfAssigned(focusPrompt, false);

        if (physicsBody != null)
        {
            physicsBody.isKinematic = false;
            physicsBody.linearVelocity = Vector3.zero;
            physicsBody.angularVelocity = Vector3.zero;
            waitingForDropImpact = true;
        }
    }

    public void PlaceInMemoryHole(Transform insertionPoint)
    {
        isInspecting = false;
        isCarried = false;
        isInserting = true;
        waitingForDropImpact = false;
        this.insertionPoint = insertionPoint;

        // Keep the visual in front of the player, then move it to the release point.
        transform.SetParent(null, true);
        SetEvidenceColliders(true);

        if (physicsBody != null)
            physicsBody.isKinematic = true;

        SetActiveIfAssigned(reportPanel, false);
        SetActiveIfAssigned(focusHighlight, false);
        SetActiveIfAssigned(focusPrompt, false);
    }

    private void MoveToMemoryHole()
    {
        if (insertionPoint == null)
        {
            isInserting = false;
            return;
        }

        float t = 1f - Mathf.Exp(-insertionSpeed * Time.deltaTime);
        Vector3 targetPosition = insertionPoint.TransformPoint(insertionPositionOffset);
        Quaternion targetRotation = insertionPoint.rotation *
            Quaternion.Euler(insertionRotationOffset);

        transform.position = Vector3.Lerp(transform.position, targetPosition, t);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, t);
        transform.localScale = Vector3.Lerp(transform.localScale, startWorldScale, t);

        if (Vector3.Distance(transform.position, targetPosition) < 0.005f &&
            Quaternion.Angle(transform.rotation, targetRotation) < 0.5f)
        {
            transform.SetPositionAndRotation(targetPosition, targetRotation);
            transform.localScale = startWorldScale;
            transform.SetParent(insertionPoint, true);
            isInserting = false;

            if (physicsBody != null)
                physicsBody.isKinematic = true;

            SetEvidenceColliders(false);
        }
    }

    private void MoveToInspectionView()
    {
        if (inspectionTarget == null)
            return;

        float t = 1f - Mathf.Exp(
            -transitionSpeed * Time.deltaTime
        );

        Vector3 targetPosition =
            inspectionTarget.TransformPoint(
                inspectionPositionOffset
            );

        Quaternion targetRotation =
            inspectionTarget.rotation *
            Quaternion.Euler(inspectionRotationOffset);

        Vector3 baseScale = transform.parent == null
            ? startWorldScale
            : startScale;

        Vector3 targetScale = baseScale * inspectionScaleMultiplier;

        // Follow the inspection target directly.
        transform.SetPositionAndRotation(
            targetPosition,
            targetRotation
        );

        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            t
        );
    }

    private void MoveToCarryView()
    {
        Transform carryAnchor = carryController != null
            ? carryController.CarryAnchor
            : null;

        if (carryAnchor == null)
        {
            MoveToInspectionView();
            return;
        }

        transform.SetPositionAndRotation(
            carryAnchor.TransformPoint(carryPositionOffset),
            carryAnchor.rotation * Quaternion.Euler(carryRotationOffset)
        );
        Vector3 baseScale = transform.parent == null
            ? startWorldScale
            : startScale;

        transform.localScale = baseScale * carryScaleMultiplier;
    }

    private void CollectForIncineration()
    {
        if (carryController != null)
            carryController.CollectEvidence(this);
    }

    private void DropAtPlayer()
    {
        Camera playerCamera = Camera.main;

        if (playerCamera == null)
            return;

        Vector3 dropPosition = playerCamera.transform.position +
            playerCamera.transform.forward * dropDistance +
            Vector3.up * dropHeight;

        DropAt(dropPosition);
    }

    private void PlayEvidenceSound(AudioClip clip)
    {
        if (evidenceAudioSource == null || clip == null)
            return;

        evidenceAudioSource.clip = clip;
        evidenceAudioSource.Play();
    }

    private static void SetActiveIfAssigned(GameObject target, bool value)
    {
        if (target != null)
            target.SetActive(value);
    }

    private void SetEvidenceColliders(bool value)
    {
        foreach (Collider evidenceCollider in evidenceColliders)
        {
            if (evidenceCollider != null)
                evidenceCollider.enabled = value;
        }
    }
}
