// Intentionally broken: the implementation was removed.
public sealed class SapphireHud : MonoBehaviour
{
    private static readonly Color Warm;
    private HudLayer layer, glass;
    private RectTransform area, block, tag, pointer;
    private CanvasGroup tagGroup;
    private CrystalHealthBar gauge;
    private CrystalFrostView crystal;
    private HudCrystal tagRing;
    private FlameIconGraphic tagFlame;
    private TMP_Text tagText;
    private RawImage frost;
    private float shownFrost;
    private void LateUpdate() { /* removed */ }
    private void PlaceTag(bool warm, bool biting) { /* removed */ }
    private void Build() { /* removed */ }
    private static Texture2D FrostTexture() { /* removed */ }
}
