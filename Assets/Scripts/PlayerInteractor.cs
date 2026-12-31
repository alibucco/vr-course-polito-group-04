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
    
        // Check the closest colliders first.
        System.Array.Sort(hits, (a, b) =>
            a.distance.CompareTo(b.distance));
    
        InspectableInteractable carriedEvidence =
            EvidenceCarryController.Instance?.CarriedEvidence;
    
        foreach (RaycastHit hit in hits)
        {
            // Ignore the evidence currently carried by the player.
            if (carriedEvidence != null &&
                hit.collider.transform.IsChildOf(
                    carriedEvidence.transform))
            {
                continue;
            }
    
            MonoBehaviour[] components =
                hit.collider.GetComponentsInParent<MonoBehaviour>();
    
            foreach (MonoBehaviour component in components)
            {
                // Ignore disabled components.
                if (component == null || !component.isActiveAndEnabled)
                    continue;
    
                if (component is IInteractable interactable)
                {
                    // Check visibility only when required.
                    if (component is InspectableInteractable evidence &&
                        evidence.RequiresLineOfSight &&
                        !IsEvidenceVisible(evidence, hit.collider))
                    {
                        continue;
                    }

                    return interactable;
                }
            }
        }
    
        return null;
    }

    private bool IsEvidenceVisible(InspectableInteractable evidence, Collider evidenceCollider)
    {
        Vector3 origin = playerCamera.transform.position;
        Vector3 target = evidenceCollider.bounds.center;

        Vector3 direction = target - origin;
        float distance = direction.magnitude;

        if (distance < 0.001f)
            return true;

        RaycastHit[] visibilityHits = Physics.RaycastAll(
            origin,
            direction.normalized,
            distance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore
        );

        System.Array.Sort(visibilityHits, (a, b) =>
            a.distance.CompareTo(b.distance));

        foreach (RaycastHit visibilityHit in visibilityHits)
        {
            Transform hitTransform =
                visibilityHit.collider.transform;

            // Ignore the player.
            if (hitTransform.IsChildOf(transform))
                continue;

            // Ignore carried evidence.
            InspectableInteractable carriedEvidence =
                EvidenceCarryController.Instance?.CarriedEvidence;

            if (carriedEvidence != null &&
                hitTransform.IsChildOf(carriedEvidence.transform))
            {
                continue;
            }

            // The evidence is directly visible.
            if (hitTransform.IsChildOf(evidence.transform))
                return true;

            // Another solid object blocks the view.
            return false;
        }

        return true;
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
        if (Mouse.current == null)
            return;
    
        if (!Mouse.current.leftButton.wasPressedThisFrame)
            return;
    
        if (currentClickable == null)
        {
            Debug.LogWarning("[Interaction] No clickable target");
            return;
        }
    
        if (currentClickable is MonoBehaviour component)
        {
            Debug.Log(
                $"[Interaction] Click on: {component.gameObject.name}" +
                $" | Script: {component.GetType().Name}"
            );
        }
    
        currentClickable.Interact();
    }

}
