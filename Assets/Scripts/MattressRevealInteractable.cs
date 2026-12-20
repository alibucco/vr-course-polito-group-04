using UnityEngine;

public class MattressRevealInteractable: MonoBehaviour, IClickInteractable
{
    [SerializeField] private GameObject hiddenBook;
    [SerializeField] private Vector3 liftOffset = new Vector3(0f, 0.4f, 0f);
    [SerializeField] private float liftSpeed = 1.5f;

    private bool revealed;
    private Vector3 startLocalPosition;
    private Vector3 targetLocalPosition;

    private void Awake()
    {
        startLocalPosition = transform.localPosition;
        targetLocalPosition = startLocalPosition + liftOffset;

        if (hiddenBook != null)
            hiddenBook.SetActive(false);
    }

    private void Update()
    {
        if (!revealed)
            return;
        
        transform.localPosition = Vector3.MoveTowards(
            transform.localPosition,
            targetLocalPosition,
            liftSpeed * Time.deltaTime
        );
    }

    public void Interact()
    {
        if (revealed)
            return;

        revealed = true;

        if (hiddenBook != null)
            hiddenBook.SetActive(true);
    }

    public void SetFocused(bool isFocused)
    {
        
    }
}
