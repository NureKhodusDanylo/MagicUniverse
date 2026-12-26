// Intentionally broken: the implementation was removed.
public class CubeInter : MonoBehaviour, IInteractable
{
    private InteractMenuAnimManager _interactMenuAnimManager;
    InteractMenuAnimManager IInteractable.interactMenuAnimManager { /* removed */ }
    public void Interact() { /* removed */ }
}
