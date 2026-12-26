// Intentionally broken: the implementation was removed.
public class Fortification : MonoBehaviour, IDamageable
{
    private float maxHp;
    private float currentHp;
    public float HP;
    public event Action OnDestroyed;
    private List<Material> materialInstances;
    private List<Color> baseColors;
    private Coroutine flashCoroutine;
    private Color damageFlashColor;
    private float damageFlashDuration;
    private static DamagePopup cachedPopupPrefab;
    public void Init(float hp, Color flashColor, float flashDuration) { /* removed */ }
    private void OnDisable() { /* removed */ }
    public void TakeDamage(float damage) { /* removed */ }
    private void PlayFlash() { /* removed */ }
    private IEnumerator FlashCoroutine() { /* removed */ }
    private void ShowDamagePopup(float damage) { /* removed */ }
    private static DamagePopup GetPopupPrefab() { /* removed */ }
}
