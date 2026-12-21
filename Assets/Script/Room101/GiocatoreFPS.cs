using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class GiocatoreFPS : MonoBehaviour
{
    public float velocita = 3f;
    public float sensibilita = 0.1f;
    public Transform camera;

    CharacterController cc;
    float pitch;
    float velY;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        if (camera == null) camera = Camera.main.transform;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        Vector2 look = Mouse.current.delta.ReadValue() * sensibilita;
        transform.Rotate(0, look.x, 0);
        pitch = Mathf.Clamp(pitch - look.y, -85f, 85f);
        camera.localEulerAngles = new Vector3(pitch, 0, 0);

        var k = Keyboard.current;
        float x = (k.dKey.isPressed ? 1 : 0) - (k.aKey.isPressed ? 1 : 0);
        float z = (k.wKey.isPressed ? 1 : 0) - (k.sKey.isPressed ? 1 : 0);
        Vector3 mov = transform.right * x + transform.forward * z;

        velY = cc.isGrounded ? -1f : velY - 9.81f * Time.deltaTime;
        cc.Move((mov.normalized * velocita + Vector3.up * velY) * Time.deltaTime);

        if (k.escapeKey.wasPressedThisFrame) Cursor.lockState = CursorLockMode.None;
    }
}