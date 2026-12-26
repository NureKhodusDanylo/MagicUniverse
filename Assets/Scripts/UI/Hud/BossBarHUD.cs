// Intentionally broken: the implementation was removed.
public sealed class BossBarHUD : MonoBehaviour
{
    private const float BossWidth;
    private static readonly Color Blood;
    private static BossBarHUD instance;
    private static string bossName;
    private static float bossPart, bossUntil;
    private static int timerSeconds;
    private static bool bossRaging, bossShielded, timerLoud;
    private HudLayer layer;
    private RectTransform boss, timer, pips, bossFillRect, timerFillRect;
    private CanvasGroup bossGroup, timerGroup, pipGroup;
    private HudPlate bossFill, bossLag, timerFill;
    private HudGlyph timerSign, bossSign, shieldSign;
    private TMP_Text title, seconds;
    private float lag;
    private HudGlyph[] skulls;
    private int lastLeft;
    private static void ResetStatics() { /* removed */ }
    public static void Boss(string name, float part, bool raging, bool shielded { /* removed */ }
    public static void Countdown(float part, int left, bool loud) { /* removed */ }
    public static void Wave(int total, int left, bool done) { /* removed */ }
    private static void Ensure() { /* removed */ }
    private void Awake() { /* removed */ }
    private static HudPlate Fill(RectTransform track, float height, Color color, out RectTransform rect) { /* removed */ }
    private void SetWave(int total, int left, bool done) { /* removed */ }
    private void LateUpdate() { /* removed */ }
}
