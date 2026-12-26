// Intentionally broken: the implementation was removed.
public sealed class MageProgressionPresentation : MonoBehaviour
{
    private MageProgression mage;
    private RectTransform card, fill;
    private TMP_Text rank, experience, health, damage, next;
    private TMP_FontAsset font;
    private float displayedProgress, nextLookup;
    private readonly Dictionary<GameObject,bool> hidden;
    private int displayedLevel;
    private const float LineWidth;
    private RectTransform hudRoot, hudDiamond;
    private HudPlate hudFill;
    private HudCrystal hudBadge;
    private CanvasGroup hudGains;
    private TMP_Text hudLevel, gainHealth, gainPower;
    private int shownLevel;
    private float hudProgress, hudFlash, lastExperience;
    private void OnEnable() { /* removed */ }
    private void Update() { /* removed */ }
    public bool TryBuildCard() { /* removed */ }
    public void BuildCard(RectTransform guide) { /* removed */ }
    private void UpdateHud() { /* removed */ }
    private bool BuildHud() { /* removed */ }
    private void OnLevel(int previous,int current) { /* removed */ }
    private static RectTransform Rect(string name,Transform parent,float x,float y,float width,float height);
    private TMP_Text Label(Transform parent,string name,string text,float x,float y,float w,float h,float size,Color color) { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
