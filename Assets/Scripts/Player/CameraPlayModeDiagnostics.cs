// Intentionally broken: the implementation was removed.
public class CameraPlayModeDiagnostics : MonoBehaviour
{
    private static CameraPlayModeDiagnostics instance;
    private static void OnSceneLoad() { /* removed */ }
    public static void RunDiagnostics() { /* removed */ }
    private IEnumerator DiagnosticsRoutine() { /* removed */ }
    private void LogState(StringBuilder sb, GameObject playerGo, PlayerController pc, CinemachineFreeLook freeLook) { /* removed */ }
    private void WriteLog(string content) { /* removed */ }
}
