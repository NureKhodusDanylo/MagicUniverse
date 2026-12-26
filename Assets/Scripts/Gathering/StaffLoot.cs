// Intentionally broken: the implementation was removed.
public static class StaffLoot
{
    public const float ChestChance;
    public const int DuplicateShards;
    private static void Register() { /* removed */ }
    private static void OnEnemyDefeated(Enemy enemy) { /* removed */ }
    public static IReadOnlyList<StaffDefinition> All { /* removed */ }
    public static bool Owns(StaffDefinition staff);
    public static int MaxLevelAt(Vector3 at, bool rich) { /* removed */ }
    public static StaffDefinition Roll(int maxLevel) { /* removed */ }
    public static StaffPickup Drop(Vector3 at, bool rich { /* removed */ }
    public static void Collect(StaffDefinition staff) { /* removed */ }
}
public sealed class StaffPickup : MonoBehaviour
{
    private const float MagnetRadius;
    private static readonly Color Gold;
    private StaffDefinition staff;
    private Transform model, player;
    private Vector3 velocity, rest;
    private float ground, nextBeam, speed;
    private bool landed, flying;
    public static StaffPickup Drop(StaffDefinition staff, Vector3 at) { /* removed */ }
    private void Begin(StaffDefinition definition, Vector3 at) { /* removed */ }
    private static Transform BuildModel(StaffDefinition definition, Transform parent) { /* removed */ }
    private void Update() { /* removed */ }
}
