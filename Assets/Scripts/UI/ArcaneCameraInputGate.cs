// Intentionally broken: the implementation was removed.
public class ArcaneCameraInputGate : MonoBehaviour
{
    private struct SavedCamera
    {
        public CinemachineFreeLook camera;
        public string xInput, yInput;
        public bool xRecenter, yRecenter;
    }
    private readonly List<SavedCamera> saved;
    private bool gated;
    private void Update() { /* removed */ }
    private void Restore() { /* removed */ }
    private void OnDisable();
}
