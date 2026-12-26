// Intentionally broken: the implementation was removed.
public class ActionPLController : MonoBehaviour
{
    private PL_Controls inputActions;
    public IInteractable ActiveInteractObject;
    public event Action<IInteractable> ReceivedInteractObject;
    public event Action<IInteractable> LostInteractObject;
    private void OnDisable() { /* removed */ }
    public void Init() { /* removed */ }
    public void PlayerInterction() { /* removed */ }
    public void ReceivedObject(IInteractable interObject) { /* removed */ }
    public void LostObject(IInteractable interObject) { /* removed */ }
}
