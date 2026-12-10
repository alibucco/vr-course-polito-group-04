public interface IInteractable
{
    void Interact();
}

public interface IFocusableInteractable : IInteractable
{
    void SetFocused(bool isFocused);
}

public interface IClickInteractable : IFocusableInteractable
{
}