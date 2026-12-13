using UnityEngine;

public class DrawerInteractable: MonoBehaviour, IClickInteractable
{
    [SerializeField] private Vector3 openOffset = new Vector3(0f, 0f, 0.3f);
    [SerializeField] private float moveSpeed = 1.5f;

    private bool isOpen;
    private Vector3 closedLocalPosition;

    private void Awake()
    {
        closedLocalPosition = transform.localPosition;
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
    }

    public void SetFocused(bool isFocused) { }
    
}
