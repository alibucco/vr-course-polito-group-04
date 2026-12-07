using UnityEngine;
using UnityEngine.InputSystem;


public interface IScrollInteractable: IInteractable
{
    void SetFocused(bool isFocused);
    void Scroll(float direction);
}

public class PlayerInteractor: MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactionDistance = 2f;
    [SerializeField] private float interactionRadius = 0.15f;

    private IInteractable currentInteractable;
    private IScrollInteractable currentScrollable;

    private void Awake()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }
    }

    private void Update()
    {
        UpdateFocus();
        ReadScroll();
    }

    private void UpdateFocus()
    {
        IInteractable nextInteractable = FindInteractableInView();

        if (nextInteractable == currentInteractable)
        {
            return;
        }

        if (currentScrollable != null)
        {
            currentScrollable.SetFocused(false);
        }

        currentInteractable = nextInteractable;
        currentScrollable = currentInteractable as IScrollInteractable;

        if (currentScrollable != null)
        {
            currentScrollable.SetFocused(true);
        }
    }

    private IInteractable FindInteractableInView()
    {
        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        RaycastHit[] hits = Physics.SphereCastAll(
            ray,
            interactionRadius,
            interactionDistance
        );

        foreach (RaycastHit hit in hits)
        {
            MonoBehaviour[] components =
                hit.collider.GetComponentsInParent<MonoBehaviour>();

            foreach (MonoBehaviour component in components)
            {
                if (component is IInteractable interactable)
                {
                    return interactable;
                }
            }
        }

        return null;
    }

    private void ReadScroll()
    {
        if (currentScrollable == null || Mouse.current == null)
        {
            return;
        }

        float scrollY = Mouse.current.scroll.ReadValue().y;

        if (Mathf.Abs(scrollY) > 0.01f)
        {
            currentScrollable.Scroll(Mathf.Sign(scrollY));
        }
    }
}
