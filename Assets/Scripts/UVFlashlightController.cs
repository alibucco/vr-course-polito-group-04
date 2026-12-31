using UnityEngine;
using UnityEngine.InputSystem;

public class UVFlashlightController : MonoBehaviour
{
    [SerializeField] private GameObject uvSpotLight;

    private bool uvIsOn;

    private void Start()
    {
        SetUV(false);
    }

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.fKey.wasPressedThisFrame)
        {
            SetUV(!uvIsOn);
        }
    }

    private void SetUV(bool value)
    {
        uvIsOn = value;

        if (uvSpotLight != null)
            uvSpotLight.SetActive(value);
    }
}