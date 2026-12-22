using UnityEngine;

public class MirrorRevealInteractable : MonoBehaviour, IClickInteractable
{
    [Header("References")]
    [SerializeField] private GameObject focusHighlight;
    [SerializeField] private GameObject hiddenPhoto;

    [Header("Reveal movement")]
    [SerializeField] private Vector3 revealOffset = new Vector3(0.35f, 0f, 0f);
    [SerializeField] private float moveSpeed = 1.5f;

    [Header("Audio")]
    [SerializeField] private AudioSource mirrorAudioSource;
    [SerializeField] private AudioClip revealSound;

    private Vector3 startLocalPosition;
    private Vector3 targetLocalPosition;
    private bool revealed;

    private void Awake()
    {
        startLocalPosition = transform.localPosition;
        targetLocalPosition = startLocalPosition;

        if (mirrorAudioSource == null)
            mirrorAudioSource = GetComponentInChildren<AudioSource>();

        if (focusHighlight != null) focusHighlight.SetActive(false);

        if (hiddenPhoto != null) hiddenPhoto.SetActive(false);
    }

    private void Update()
    {
        transform.localPosition = Vector3.MoveTowards(
            transform.localPosition,
            targetLocalPosition,
            moveSpeed * Time.deltaTime
        );

        // Disable interaction once the mirror has finished moving.
        if (revealed &&
            transform.localPosition == targetLocalPosition)
        {
            enabled = false;
        }
    }

    public void Interact()
    {
        if (revealed) return;

        revealed = true;

        targetLocalPosition = startLocalPosition + revealOffset;

        if (focusHighlight != null)
            focusHighlight.SetActive(false);

        if (hiddenPhoto != null)
            hiddenPhoto.SetActive(true);

        PlayRevealSound();
    }

    private void PlayRevealSound()
    {
        if (mirrorAudioSource == null || revealSound == null)
            return;

        mirrorAudioSource.clip = revealSound;
        mirrorAudioSource.Play();
    }

    public void SetFocused(bool isFocused)
    {
        if (focusHighlight != null && !revealed) focusHighlight.SetActive(isFocused);
    }
}
