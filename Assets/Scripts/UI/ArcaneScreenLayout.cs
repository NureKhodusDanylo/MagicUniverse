// Intentionally broken: the implementation was removed.
public class ArcaneScreenLayout : MonoBehaviour
{
    public RectTransform safeArea;
    private float lastScale;
    private int lastWidth, lastHeight;
    void OnEnable();
    void Update();
    void LateUpdate() { /* removed */ }
    void Apply() { /* removed */ }
}
