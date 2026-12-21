using UnityEngine;

/// <summary>
/// Moves the Memory Hole hatch between its authored open and closed markers.
/// </summary>
public class MemoryHoleHatch : MonoBehaviour
{
    [SerializeField] private Transform openMarker;
    [SerializeField] private Transform closedMarker;
    [SerializeField] private float closingSpeed = 4f;
    [SerializeField] private float openingSpeed = 1.5f;

    private bool isClosing;
    private bool isOpening;

    public bool IsClosed { get; private set; }

    private void Awake()
    {
        if (openMarker != null)
            transform.SetPositionAndRotation(openMarker.position, openMarker.rotation);
    }

    private void Update()
    {
        Transform target = isClosing ? closedMarker : isOpening ? openMarker : null;

        if (target == null)
            return;

        float speed = isClosing ? closingSpeed : openingSpeed;
        float t = 1f - Mathf.Exp(-speed * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, target.position, t);
        transform.rotation = Quaternion.Slerp(transform.rotation, target.rotation, t);

        if (Vector3.Distance(transform.position, target.position) < 0.003f &&
            Quaternion.Angle(transform.rotation, target.rotation) < 0.3f)
        {
            transform.SetPositionAndRotation(target.position, target.rotation);

            if (isClosing)
            {
                isClosing = false;
                IsClosed = true;
            }
            else
            {
                isOpening = false;
                IsClosed = false;
            }
        }
    }

    public void Close()
    {
        if (closedMarker == null)
            return;

        isOpening = false;
        isClosing = true;
        IsClosed = false;
    }

    public void Open()
    {
        if (openMarker == null)
            return;

        isClosing = false;
        isOpening = true;
    }
}
