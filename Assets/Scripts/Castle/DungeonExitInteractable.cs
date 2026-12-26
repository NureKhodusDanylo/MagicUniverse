// Intentionally broken: the implementation was removed.
public class DungeonExitInteractable : MonoBehaviour, IInteractable
{
    private InteractMenuAnimManager _interactMenuAnimManager;
    InteractMenuAnimManager IInteractable.interactMenuAnimManager { /* removed */ }
    private void Awake() { /* removed */ }
    public void SetAnimManager(InteractMenuAnimManager anim) { /* removed */ }
    public void Interact() { /* removed */ }
}
