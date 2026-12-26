// Intentionally broken: the implementation was removed.
public class EnemyLevelData : MonoBehaviour
{
    private int level;
    private float scaledHP;
    private float scaledDamage;
    public int Level;
    public float ScaledHP;
    public float ScaledDamage;
    public float SpeedMultiplier { /* removed */ }
    public float SizeMultiplier { /* removed */ }
    private Vector3 originalScale;
    private bool capturedScale;
    public void SetAppearance(float size, float speed) { /* removed */ }
    public void SetLevel(int newLevel, float hp, float damage) { /* removed */ }
}
