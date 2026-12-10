using UnityEngine;
using UnityEngine.InputSystem;


public interface IScrollInteractable: IFocusableInteractable
{
    void Scroll(float direction);
}

public class PlayerInteractor: MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactionDistance = 2f;
    [SerializeField] private float interactionRadius = 0.45f;

    private IInteractable currentInteractable;
    private IFocusableInteractable currentFocusable;
    private IScrollInteractable currentScrollable;
    private IClickInteractable currentClickable;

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
        ReadClick();
    }

    private void UpdateFocus()
    {
        IInteractable nextInteractable = FindInteractableInView();

        if (nextInteractable == currentInteractable)
        {
            return;
        }

        if (currentFocusable != null)
        {
            currentFocusable.SetFocused(false);
        }

        currentInteractable = nextInteractable;
        currentFocusable = currentInteractable as IFocusableInteractable;
        currentScrollable = currentInteractable as IScrollInteractable;
        currentClickable = currentInteractable as IClickInteractable;

        if (currentFocusable != null)
        {
            currentFocusable.SetFocused(true);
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

    private void ReadClick()
    {
        if (currentClickable == null || Mouse.current == null)
        {
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            currentClickable.Interact();
        }
    }
}
