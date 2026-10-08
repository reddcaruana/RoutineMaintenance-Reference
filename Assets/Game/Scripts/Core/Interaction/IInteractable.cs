namespace Game.Core.Interaction
{
    // An interface is a promise.
    // A pickup and a switch both offer Interact(), even though they do different things.
    public interface IInteractable
    {
        void Interact();
    }
}
