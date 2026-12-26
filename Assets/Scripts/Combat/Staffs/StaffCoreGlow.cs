// Intentionally broken: the implementation was removed.
public sealed class StaffCoreGlow : MonoBehaviour
{
    private const float MinCooldown;
    private static readonly int EmissionId;
    private StaffCombatController combat;
    private Material gem;
    private Material[] copies;
    private Color restEmission, glowColor;
    private float flareAt;
    private bool charging;
    public static void Attach(GameObject model, StaffCombatController combat) { /* removed */ }
    private bool FindGem() { /* removed */ }
    private void Started(int comboStep, float cooldown) { /* removed */ }
    private void Update() { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
