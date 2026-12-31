using UnityEngine;
using StarterAssets;

public class PlayerFootsteps : MonoBehaviour
{
    [Header("Riferimenti")]
    [SerializeField] private AudioSource footstepSource;
    [SerializeField] private AudioClip[] footstepClips; // Trascina qui i 6 file dei passi

    [Header("Ritmo e Variazione")]
    [Tooltip("Metri percorsi tra un passo e il successivo")]
    [SerializeField] private float stepDistance = 1.8f;
    [SerializeField] private float minPitch = 0.92f;
    [SerializeField] private float maxPitch = 1.08f;
    [SerializeField] private float volume = 0.6f;

    private FirstPersonController firstPersonController;
    private Vector3 lastPosition;
    private float distanceAccumulated;
    private int lastClipIndex = -1;

    private void Start()
    {
        lastPosition = transform.position;
        firstPersonController = GetComponent<FirstPersonController>();

        if (footstepSource == null)
        {
            footstepSource = GetComponentInChildren<AudioSource>();
        }
    }

    private void Update()
    {
        Vector3 currentPosition = transform.position;

        // Misura solo lo spostamento orizzontale (piano X-Z)
        Vector3 horizontalDelta = new Vector3(
            currentPosition.x - lastPosition.x,
            0f,
            currentPosition.z - lastPosition.z
        );
        lastPosition = currentPosition;

        // Se il player sta saltando o cadendo, non riproduce passi
        if (firstPersonController != null && !firstPersonController.Grounded)
        {
            return;
        }

        float moved = horizontalDelta.magnitude;

        if (moved < 0.001f)
        {
            return;
        }

        distanceAccumulated += moved;

        if (distanceAccumulated >= stepDistance)
        {
            PlayRandomFootstep();
            distanceAccumulated = 0f;
        }
    }

    private void PlayRandomFootstep()
    {
        if (footstepSource == null || footstepClips == null || footstepClips.Length == 0)
            return;

        int index = Random.Range(0, footstepClips.Length);

        // Evita di ripetere due volte di fila lo stesso file
        if (footstepClips.Length > 1 && index == lastClipIndex)
        {
            index = (index + 1) % footstepClips.Length;
        }

        lastClipIndex = index;
        footstepSource.pitch = Random.Range(minPitch, maxPitch);
        footstepSource.PlayOneShot(footstepClips[index], volume);
    }
}
