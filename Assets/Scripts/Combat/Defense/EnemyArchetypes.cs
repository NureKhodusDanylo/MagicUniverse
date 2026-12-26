// Intentionally broken: the implementation was removed.
public static class EnemyArchetypes
{
    public sealed class Archetype
    {
        public string id, name, basePrefab, rule, answer;
        public BodyClass bodyClass;
        public float armor, shieldCharges, hpMultiplier;
        public float reward;
        public int count;
        public Color tint;
    }
    public static readonly Archetype Swarm { /* removed */ }
    public static readonly Archetype Ironclad { /* removed */ }
    public static readonly Archetype Shieldbearer { /* removed */ }
    public static readonly Archetype Colossus { /* removed */ }
    public static readonly Archetype Runt { /* removed */ }
    public static readonly Archetype Brute { /* removed */ }
    public static readonly Archetype Rank { /* removed */ }
    public static readonly Archetype Target { /* removed */ }
    public static readonly Archetype[] All { /* removed */ }
    public static Archetype Find(string id) { /* removed */ }
    public static bool IsMass(string id);
    public static bool IsAnchor(string id);
    public static float RewardOf(Component enemy) { /* removed */ }
    public static int Scale(int count, float share) { /* removed */ }
    public static void Apply(GameObject enemy, Archetype type, float baseHp) { /* removed */ }
}
