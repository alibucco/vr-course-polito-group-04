using UnityEngine;

public class DoorInteractable : MonoBehaviour, IClickInteractable
{
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float openSpeed = 3f;

    [Header("Audio")]
    [SerializeField] private AudioSource doorAudioSource;
    [SerializeField] private AudioClip openingSound;
    [SerializeField] private AudioClip closingSound;

    private bool isOpen;
    private Quaternion closedRotation;
    private Quaternion openRotation;

    private void Awake()
    {
        closedRotation = transform.localRotation;
        openRotation = closedRotation * Quaternion.AngleAxis(openAngle, Vector3.forward);

        if (doorAudioSource == null)
        {
            doorAudioSource = GetComponentInChildren<AudioSource>();
        }
    }

    private void Update()
    {
        Quaternion targetRotation = isOpen ? openRotation : closedRotation;

        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            targetRotation,
            openSpeed * Time.deltaTime
        );
    }

    public void Interact()
    {
        isOpen = !isOpen;
        PlayDoorSound(isOpen);
    }

    private void PlayDoorSound(bool opening)
    {
        if (doorAudioSource == null) return;

        AudioClip clipToPlay = opening ? openingSound : closingSound;
        if (clipToPlay == null) return;

        doorAudioSource.clip = clipToPlay;
        doorAudioSource.Play();
    }

    public void SetFocused(bool isFocused)
    {

    }
}
