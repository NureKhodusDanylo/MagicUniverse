// Intentionally broken: the implementation was removed.
public sealed class CastleHUD : MonoBehaviour
{
    public static CastleHUD Instance { /* removed */ }
    public static int SealsLit, SealsTotal;
    const float Left;
    static readonly Color Gold;
    sealed class Counter
    {
        public RectTransform rect;
        public HudGlyph sign;
        public TMP_Text text;
        public int shown;
        public float bump;
    }
    HudLayer layer;
    RectTransform row, gifts, ring;
    Counter coins, keys, shards;
    readonly List<HudGlyph> seals;
    HudGlyph curse;
    CanvasGroup rowGroup, ringGroup;
    readonly List<CanvasGroup> giftPlates;
    HudGlyph[] sockets;
    int shardsShown;
    float ringBump;
    GameObject offerRoot;
    CursorLockMode previousLock;
    bool previousVisible, choosing;
    float previousTimeScale;
    CastleRun.GiftInfo[] shownOffer;
    void Awake() { /* removed */ }
    void OnDestroy() { /* removed */ }
    void Build() { /* removed */ }
    Counter MakeCounter(HudGlyph.Kind kind,Color color) { /* removed */ }
    void RefreshRing() { /* removed */ }
    void RefreshGifts() { /* removed */ }
    float Place(Counter counter,float x,int value,bool show) { /* removed */ }
    void Update() { /* removed */ }
    void UpdateOffer() { /* removed */ }
    void BuildOffer(CastleRun.GiftInfo[] offer) { /* removed */ }
}
