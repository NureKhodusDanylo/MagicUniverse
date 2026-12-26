// Intentionally broken: the implementation was removed.
public abstract class FormModifier : ScriptableObject
{
    public string displayName;
    public string description;
    public Sprite icon;
    public int shardCost;
    public float dropChance;
    public FormModifier[] incompatibleWith;
    public bool Clashes(FormModifier other);
    public string ItemId;
    public abstract ShardType Form { /* removed */ }
    public virtual bool AppliesTo(ShardType form);
    public virtual Vector2 GlyphPoint(float t);
    public virtual void ShapePattern(Shape source, List<PatternCopy> copies) { /* removed */ }
    public virtual void OnPattern(Shape source) { /* removed */ }
    public abstract void Apply(GameObject spawned, Shape owner, int spawnIndex);
}
public enum BendSide { /* removed */ }
public abstract class LaserBeamModifier : FormModifier
{
    public override ShardType Form;
    public override void Apply(GameObject spawned, Shape owner, int spawnIndex) { /* removed */ }
    public BeamModifier CreateBeamModifier(int spawnIndex);
    protected abstract BeamModifier CreateFor(int spawnIndex);
}
public abstract class LaserPathModifier : LaserBeamModifier
{
    public float roll;
    public BendSide side;
    protected sealed override BeamModifier CreateFor(int spawnIndex) { /* removed */ }
    protected abstract BeamModifier Create(float roll);
}
public abstract class ModifierBehaviour : MonoBehaviour
{
    protected virtual void OnDisable();
    public static T Attach<T>(GameObject target) where T : ModifierBehaviour { /* removed */ }
    public static Enemy NearestEnemy(Vector3 point, float range, Enemy except { /* removed */ }
}
public static class Glyphs
{
    public static Vector2 Polyline(float t, params Vector2[] points) { /* removed */ }
    public static float Triangle(float u);
}
