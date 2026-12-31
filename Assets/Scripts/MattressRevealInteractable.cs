using UnityEngine;

public class MattressRevealInteractable : MonoBehaviour, IClickInteractable
{
    [Header("Evidence")]
    [SerializeField] private GameObject hiddenBook;

    [Header("Lift motion")]
    [SerializeField] private Vector3 liftRotationEuler = new Vector3(0f, 0f, -20f);
    [SerializeField] private float rotationSpeed = 75f;
    [SerializeField] private float revealTolerance = 1f;

    [Header("Audio")]
    [SerializeField] private AudioSource mattressAudioSource;
    [SerializeField] private AudioClip liftSound;
    [SerializeField] private AudioClip lowerSound;

    private bool bookRevealed;
    private bool isLifted;

    private Quaternion closedLocalRotation;
    private Quaternion liftedLocalRotation;
    private Rigidbody hiddenBookBody;

    private void Awake()
    {
        closedLocalRotation = transform.localRotation;
        liftedLocalRotation = closedLocalRotation * Quaternion.Euler(liftRotationEuler);

        if (mattressAudioSource == null)
        {
            mattressAudioSource = GetComponentInChildren<AudioSource>();
        }

        if (hiddenBook != null)
        {
            hiddenBookBody = hiddenBook.GetComponent<Rigidbody>();

            if (hiddenBookBody != null)
                hiddenBookBody.isKinematic = true;

            hiddenBook.SetActive(false);
        }
    }

    private void Update()
    {
        Quaternion targetRotation = isLifted ? liftedLocalRotation : closedLocalRotation;

        transform.localRotation = Quaternion.RotateTowards(
            transform.localRotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );

        if (isLifted && !bookRevealed && Quaternion.Angle(transform.localRotation, liftedLocalRotation) <= revealTolerance)
        {
            bookRevealed = true;

            if (hiddenBook != null)
            {
                hiddenBook.SetActive(true);
            }
        }
    }

    public void Interact()
    {
        isLifted = !isLifted;
        PlayMattressSound(isLifted);
    }

    private void PlayMattressSound(bool lifting)
    {
        if (mattressAudioSource == null) return;

        AudioClip clipToPlay = lifting ? liftSound : lowerSound;
        if (clipToPlay == null) return;

        mattressAudioSource.clip = clipToPlay;
        mattressAudioSource.Play();
    }

    public void SetFocused(bool isFocused)
    {

    }
}
