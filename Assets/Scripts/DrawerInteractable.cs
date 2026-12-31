using UnityEngine;

public class DrawerInteractable : MonoBehaviour, IClickInteractable
{
    [SerializeField] private Vector3 openOffset = new Vector3(0f, 0f, 0.3f);
    [SerializeField] private float moveSpeed = 1.5f;

    [Header("Audio")]
    [SerializeField] private AudioSource drawerAudioSource;
    [SerializeField] private AudioClip openingSound;
    [SerializeField] private AudioClip closingSound;

    private bool isOpen;
    private Vector3 closedLocalPosition;

    private void Awake()
    {
        closedLocalPosition = transform.localPosition;

        if (drawerAudioSource == null)
        {
            drawerAudioSource = GetComponentInChildren<AudioSource>();
        }
    }

    private void Update()
    {
        Vector3 targetPosition = closedLocalPosition + (isOpen ? openOffset : Vector3.zero);

        transform.localPosition = Vector3.MoveTowards(
            transform.localPosition,
            targetPosition,
            moveSpeed * Time.deltaTime
        );
    }

    public void Interact()
    {
        isOpen = !isOpen;
        PlayDrawerSound(isOpen);
    }

    private void PlayDrawerSound(bool opening)
    {
        if (drawerAudioSource == null) return;

        AudioClip clipToPlay = opening ? openingSound : closingSound;
        if (clipToPlay == null) return;

        drawerAudioSource.clip = clipToPlay;
        drawerAudioSource.Play();
    }

    public void SetFocused(bool isFocused) { }
}
