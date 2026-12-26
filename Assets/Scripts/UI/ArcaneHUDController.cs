// Intentionally broken: the implementation was removed.
public class ArcaneHUDController : MonoBehaviour
{
    public Player player;
    public MagicWeapon magicWeapon;
    public MagicFormSelector formSelector;
    public float maximumHealth;
    public Image healthFill;
    public Image healthLagFill;
    public CrystalHealthBar healthBar;
    public TMP_Text healthValue;
    public TMP_Text healthStatus;
    public CrystalHeartView heart;
    public TMP_Text spellStatus;
    public TMP_Text formCountText;
    public TMP_Text[] spellLabels;
    public TMP_Text[] spellRunes;
    public Image[] spellHighlights;
    public GameObject[] spellOccupied;
    public CrystalIconGraphic[] spellIcons;
    public CanvasGroup combatCanvasGroup;
    private bool healthInitialized, heartBound, trayHidden;
    private float valueUntil, lastShownHealth;
    private void HideTray() { /* removed */ }
    private float displayedHealth;
    private float trailingHealth;
    private float nextLookup;
    private void LateUpdate() { /* removed */ }
    private void RefreshHealth() { /* removed */ }
    public CrystalHeartView InstallHeart() { /* removed */ }
    private void OnHeartBeat(float danger) { /* removed */ }
}
