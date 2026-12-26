// Intentionally broken: the implementation was removed.
public sealed class StaffHUDWidget : MonoBehaviour
{
    private const float Medal;
    private static readonly Color Ready;
    private static readonly Color CellGold;
    private sealed class FormSlot
    {
        public RectTransform rect, dots;
        public CrystalGlassFrame frame;
        public HudCrystal window;
        public RawImage picture;
        public Shape shape;
        public float popAt;
    }
    private sealed class Boon
    {
        public MeleeBoon kind;
        public RectTransform rect;
        public HudCrystal rim;
        public CanvasGroup group;
    }
    private StaffCombatController combat;
    private MeleeSpellCaster caster;
    private MagicWeapon weapon;
    private MagicFormSelector selector;
    private HudLayer layer;
    private RectTransform row, medal, boonRow;
    private HudCrystal cooldown, enchant, cell;
    private RawImage enchantCrystal;
    private StaffPreviewImage model;
    private StaffDefinition shown;
    private readonly List<FormSlot> slots;
    private readonly List<Boon> boons;
    private RectTransform strikeHint, castHint, formsHint;
    private float nextLookup, lastRemaining, readyAt;
    private int lastCount, enchantMost;
    private bool wasSelecting;
    private static float fullAt;
    public static void Full();
    private static void RegisterSceneBinding() { /* removed */ }
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode);
    private static void Bootstrap() { /* removed */ }
    private void Awake() { /* removed */ }
    private static RectTransform Mouse(Transform parent, HudGlyph.Kind kind, Vector2 at) { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private void RefreshEnchantment(StaffCombatController.CombatStatus status) { /* removed */ }
    private int RefreshSlots(float now) { /* removed */ }
    private FormSlot CreateSlot(int index) { /* removed */ }
    private void Fill(FormSlot slot, Shape shape, float now) { /* removed */ }
    private Texture Picture(ShardType type);
    private GameObject Prefab(ShardType type) { /* removed */ }
    private static HudGlyph.Kind Sign(MeleeBoon boon) { /* removed */ }
    private void RefreshBoons() { /* removed */ }
    private void RefreshHints(int count, float now) { /* removed */ }
    private static void Show(RectTransform hint, bool on) { /* removed */ }
}
