// Intentionally broken: the implementation was removed.
public class ShardHUDSlot : MonoBehaviour
{
    public ShardDefinition definition;
    private RawImage previewImage;
    private Image backgroundImage;
    private Image glowRingImage;
    private TextMeshProUGUI countText;
    private CanvasGroup _cg;
    private bool _textureAssigned;
    private Vector3 _baseScale;
    private void Awake();
    private void Start() { /* removed */ }
    private void Update() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private void TryAssignTexture() { /* removed */ }
    private void HandleChanged(ShardType type, int newCount) { /* removed */ }
    private void Refresh(int count) { /* removed */ }
    private void ApplyColors() { /* removed */ }
    private IEnumerator PopRoutine() { /* removed */ }
}
