using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(DecalProjector))]
public class UVDecalReveal : MonoBehaviour
{
    [SerializeField] private Light uvSpotlight;
    [SerializeField] private float revealRange = 4f;

    [Header("Dissolvenza")]
    [SerializeField] private float fadeInDuration = 0.05f;
    [SerializeField] private float fadeOutDuration = 0.005f;

    [Range(0.1f, 1f)]
    [SerializeField] private float revealBeamSize = 0.5f;

    private DecalProjector decal;
    private float currentOpacity;

    private void Awake()
    {
        decal = GetComponent<DecalProjector>();
        decal.enabled = true;
        currentOpacity = 0f;
        decal.fadeFactor = 0f;
    }

    private void Update()
    {
        bool isInUVBeam = false;

        if (uvSpotlight != null && uvSpotlight.isActiveAndEnabled)
        {
            Vector3 directionToDecal =
                transform.position - uvSpotlight.transform.position;

            isInUVBeam =
                directionToDecal.magnitude <= revealRange &&
                Vector3.Angle(
                    uvSpotlight.transform.forward,
                    directionToDecal
                ) <= uvSpotlight.spotAngle * 0.5f * revealBeamSize;
        }

        float targetOpacity = isInUVBeam ? 1f : 0f;
        float duration = isInUVBeam ? fadeInDuration : fadeOutDuration;

        // Evita una divisione per zero se la durata è impostata a 0.
        float speed = duration > 0f ? 1f / duration : float.PositiveInfinity;

        currentOpacity = Mathf.MoveTowards(
            currentOpacity,
            targetOpacity,
            speed * Time.deltaTime
        );

        decal.fadeFactor = currentOpacity;
    }
}