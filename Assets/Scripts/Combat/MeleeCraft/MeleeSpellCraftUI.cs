// Intentionally broken: the implementation was removed.
public sealed class MeleeSpellCraftUI : MonoBehaviour
{
    private const float Width;
    private const float NodeWidth;
    private const float SlotsTop;
    private const float ColumnStep;
    private const int WandSlotsPerRow;
    private enum DragKind { /* removed */ }
    private struct Target
    {
        public int node, slot;
        public bool canvas;
        public static Target None { /* removed */ }
        public bool IsPort;
        public bool IsNode;
    }
    private static MeleeSpellCraftUI instance;
    public static bool IsOpen;
    private RectTransform root, cards, placement, ghost, wands, inventoryPanel;
    private ArcanePanelGraphic inventoryFrame;
    private MeleeSpellGraphView view;
    private MeleeSpellLineGraphic links, overlay;
    private MeleeSpellPreview preview;
    private TMP_Text header, stats, details, hint, inventoryTitle, zoomLabel, wandTitle;
    private MeleeSpellCaster caster;
    private int selected;
    private (int parent, int slot) pendingSlot;
    private MeleeProjectileItem hovered;
    private StaffDefinition hoveredWand;
    private int hoveredNode;
    private MeleeSpellOverlap.Result overlap;
    private bool sliderRefused;
    private static readonly Color Clash;
    private const string ClashHex;
    private string notice;
    private float noticeUntil;
    private DragKind drag;
    private MeleeProjectileItem draggingItem;
    private int dragNode;
    private Vector2 dragOffset, cursor;
    private (int parent, int slot) wireFrom;
    private Target target;
    private bool overInventory;
    private const int CardColumns;
    private const float CardWidth;
    private List<MeleeProjectileItem> owned;
    private readonly Dictionary<string, MeleeProjectileCardView> cardViews;
    private readonly List<string> stale;
    private TMP_Text emptyInventory;
    private bool inventoryDirty;
    private readonly List<RectTransform> nodeViews;
    private readonly List<Action> refreshers;
    private MeleeSpellTree Tree;
    private MeleeSpellNode Selected;
    private StaffCombatController Combat;
    private float StaffDamage;
    private bool Dragging;
    public static void Toggle() { /* removed */ }
    public static void Open() { /* removed */ }
    public static void CloseIfOpen() { /* removed */ }
    private void Show() { /* removed */ }
    public void Close() { /* removed */ }
    private void OnEnable();
    private void OnDisable();
    private void OnDestroy() { /* removed */ }
    private void OnInventoryChanged();
    private void Update() { /* removed */ }
    private void Build() { /* removed */ }
    private void BuildGraph(RectTransform frame) { /* removed */ }
    private void BuildPlacement(RectTransform panel) { /* removed */ }
    private void Slider(float x, ref float y, string label, float min, float max, bool whole, Func<float> get, Action<float> set, Func<float, string> format) { /* removed */ }
    private void RefreshAll() { /* removed */ }
    private void RefreshHeader() { /* removed */ }
    private string HintText() { /* removed */ }
    private void Notice(string text) { /* removed */ }
    private void RefreshDetails() { /* removed */ }
    private string ClashNote(int index) { /* removed */ }
    private void RecheckOverlap() { /* removed */ }
    private void RefreshPlacement() { /* removed */ }
    private void OnPlacementEdited() { /* removed */ }
    private void Select(int index) { /* removed */ }
    private float NodeHeight(int index);
    private Vector2 Pos(int index);
    private Rect NodeRect(int index);
    private Vector2 InPort(int index);
    private Vector2 OutPort(int index, int slot);
    private static Vector2 L(Vector2 graph);
    private int NodeAt(Vector2 point, float reach { /* removed */ }
    private Target PortAt(Vector2 point, Func<int, int, bool> accept) { /* removed */ }
    private Rect Bounds() { /* removed */ }
    private void FitView() { /* removed */ }
    private void Arrange(bool all) { /* removed */ }
    private void LayoutRows(int index, float[] rows, ref int leaves) { /* removed */ }
    private void FreeSpot(int index) { /* removed */ }
    private void ArrangeAll() { /* removed */ }
    private void RebuildGraph() { /* removed */ }
    private void DrawLinks() { /* removed */ }
    private void DrawOverlay() { /* removed */ }
    private void Outline(int index, Color color) { /* removed */ }
    private static readonly Color Backfire;
    private DotType? DotOf(int index);
    private bool PairWithParent(int index, out DotReaction reaction, out bool wrong) { /* removed */ }
    private void DotLine(RectTransform box, int index) { /* removed */ }
    private RectTransform NodeBlock(int index) { /* removed */ }
    private static MeleeSpellGraphHandle Port(RectTransform box, Vector2 at, Color color, bool filled, bool pending, bool usable) { /* removed */ }
    private void BeginNodeDrag(int index, PointerEventData data) { /* removed */ }
    private void NodeDragged(PointerEventData data) { /* removed */ }
    private void EndNodeDrag(PointerEventData data) { /* removed */ }
    private void BeginWire((int parent, int slot) from, int moving, PointerEventData data) { /* removed */ }
    private void WireDragged(PointerEventData data) { /* removed */ }
    private Target WireTarget() { /* removed */ }
    private void EndWire(PointerEventData data) { /* removed */ }
    private void BeginCardDrag(MeleeProjectileItem item, PointerEventData data) { /* removed */ }
    private void CardDragged(PointerEventData data) { /* removed */ }
    private void EndCardDrag(PointerEventData data) { /* removed */ }
    private (int parent, int slot) CanvasSlot() { /* removed */ }
    private void TrackInventory(Vector2 screen, bool allowed) { /* removed */ }
    private void ClearDrag() { /* removed */ }
    private void RebuildInventory() { /* removed */ }
    private void LayoutCards() { /* removed */ }
    private List<StaffDefinition> OwnedStaffs() { /* removed */ }
    private void RebuildWands() { /* removed */ }
    private float WandCard(StaffDefinition staff, float y) { /* removed */ }
    private static void WandRow(RectTransform card, float width, int row, string label, string value) { /* removed */ }
    private string WandDetails(StaffDefinition staff) { /* removed */ }
    private void Equip(StaffDefinition staff) { /* removed */ }
    private void Attach(int parent, int slot, MeleeProjectileItem item, Vector2? at) { /* removed */ }
    private void Replace(int index, MeleeProjectileItem item) { /* removed */ }
    private void MoveNode(int index, int parent, int slot) { /* removed */ }
    private void Use(MeleeProjectileItem item) { /* removed */ }
    private void RemoveSelected();
    private void RemoveNode(int index) { /* removed */ }
    private void Edited() { /* removed */ }
    private void ResetPlacement() { /* removed */ }
}
