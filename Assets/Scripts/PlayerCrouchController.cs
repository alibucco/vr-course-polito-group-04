using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerCrouchController : MonoBehaviour
{
    [SerializeField] private Transform cameraTarget;

    [Header("Crouch settings")]
    [Range(0.35f, 0.9f)]
    [SerializeField] private float crouchHeightMultiplier = 0.55f;
    [SerializeField] private float cameraDrop = 0.55f;
    [SerializeField] private float transitionSpeed = 10f;

    private CharacterController controller;
    private bool crouching;
    private float standingHeight;
    private Vector3 standingCenter;
    private Vector3 standingCameraLocalPosition;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        standingHeight = controller.height;
        standingCenter = controller.center;

        if (cameraTarget != null)
            standingCameraLocalPosition = cameraTarget.localPosition;
    }

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.cKey.wasPressedThisFrame)
        {
            crouching = !crouching;
        }

        float targetHeight = crouching
            ? standingHeight * crouchHeightMultiplier
            : standingHeight;

        float t = 1f - Mathf.Exp(-transitionSpeed * Time.deltaTime);

        controller.height = Mathf.Lerp(
            controller.height,
            targetHeight,
            t
        );

        float heightDifference = standingHeight - controller.height;
        controller.center = standingCenter -
                            new Vector3(0f, heightDifference * 0.5f, 0f);

        if (cameraTarget != null)
        {
            Vector3 targetCameraPosition = crouching
                ? standingCameraLocalPosition - Vector3.up * cameraDrop
                : standingCameraLocalPosition;

            cameraTarget.localPosition = Vector3.Lerp(
                cameraTarget.localPosition,
                targetCameraPosition,
                t
            );
        }
    }
}