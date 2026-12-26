// Intentionally broken: the implementation was removed.
public sealed class PauseMenu : MonoBehaviour
{
    private const float Width;
    private static readonly Color Gold;
    private static PauseMenu instance;
    public static bool IsOpen;
    private RectTransform root;
    private readonly List<System.Action> refreshers;
    private float pausedScale;
    public static void Toggle() { /* removed */ }
    public static void Open() { /* removed */ }
    public static void Close() { /* removed */ }
    private void Show() { /* removed */ }
    private void Hide() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private void Build() { /* removed */ }
    private void Volume(Transform parent, float y, string label, GameVolume.Bus bus) { /* removed */ }
    private static void Quit() { /* removed */ }
}
