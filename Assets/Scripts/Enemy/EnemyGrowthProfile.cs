// Intentionally broken: the implementation was removed.
public sealed class EnemyGrowthProfile : ScriptableObject
{
    public sealed class Stat
    {
        public float baseValue;
        public float perLevel;
        public float quadratic;
        public AnimationCurve multiplier;
        public float maximum;
        public float Evaluate(int level) { /* removed */ }
        public static Stat Linear(float start, float growth, float cap) { /* removed */ }
    }
    public float distanceMultiplier;
    public int levelOffset;
    public int maximumLevel;
    public Stat health;
    public Stat damage;
    public Stat speed;
    public Stat size;
}
