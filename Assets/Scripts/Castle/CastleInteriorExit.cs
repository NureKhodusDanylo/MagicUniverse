// Intentionally broken: the implementation was removed.
public class CastleInteriorExit : MonoBehaviour, IInteractable
{
    private InteractMenuAnimManager animationManager;
    InteractMenuAnimManager IInteractable.interactMenuAnimManager { /* removed */ }
    private void Awake();
    public void Interact();
}
