// Intentionally broken: the implementation was removed.
public abstract class Shape : MonoBehaviour, IModifiable, IDestroyable
{
    public GameObject BaseObjectPref;
    protected Transform SpawnPoint;
    public Transform SpawnTransform;
    private GameObject baseObject;
    public GameObject BaseObject { /* removed */ }
    public List<FormModifier> Modifiers;
    private int modifiedSpawns;
    private readonly List<FormModifier> inheritedModifiers;
    public List<FormModifier> AllModifiers { /* removed */ }
    public void Inherit(Shape previous) { /* removed */ }
    public void ApplyModifiers(GameObject spawned) { /* removed */ }
    private Transform spellOwner;
    private float preparedDamage;
    private ShardType preparedForm;
    public void PrepareDamage(Transform owner, float damage, ShardType form) { /* removed */ }
    public float PreparedDamage;
    public Transform SpellOwner;
    public StaffSpellDamagePayload BindDamagePayload(GameObject spawned, float duration { /* removed */ }
    public GameObject Parent { /* removed */ }
    public Shape NextShape;
    public Vector3 Position { /* removed */ }
    public Quaternion Rotation { /* removed */ }
    public float ScaleFactor { /* removed */ }
    public float DurationMultiplier { /* removed */ }
    public float StaffDamageMultiplier { /* removed */ }
    public float StaffPowerMultiplier { /* removed */ }
    public float StaffCastSpeedMultiplier { /* removed */ }
    public int TotalSpellCount { /* removed */ }
    public virtual float GetDefaultDuration();
    public float ActiveDuration;
    public static Dictionary<Type, Action<IModifiable, Shape>> ShapeTypeIModifiable { /* removed */ }
    public bool IsCastRoot { /* removed */ }
    public void SetUpForFirst() { /* removed */ }
    public void ApplyStaffModifiers(float damageMultiplier, float powerMultiplier, float durationMultiplier, float castSpeedMultiplier) { /* removed */ }
    public float ModifyDamage(float baseDamage) { /* removed */ }
    public void SetPropagationParameters(Vector3 position, Quaternion rotation, float scaleFactor, float durationMultiplier, int totalSpellCount) { /* removed */ }
    public virtual void ShapeLogic() { /* removed */ }
    private List<PatternCopy> PatternCopies() { /* removed */ }
    private void RunCopy(PatternCopy copy, Vector3 position, Quaternion rotation, float scale, Action<IModifiable, Shape> action) { /* removed */ }
    private IEnumerator DelayedCopy(PatternCopy copy, Vector3 position, Quaternion rotation, float scale, Action<IModifiable, Shape> action) { /* removed */ }
    public virtual void BaseLogic() { /* removed */ }
    public virtual void Deactivate(GameObject obj) { /* removed */ }
    public void DeactivateAfter(float delay) { /* removed */ }
    protected IEnumerator DeactivateAfterDelay(float delay, GameObject obj) { /* removed */ }
    public abstract void SphereModify(Shape shape);
    public abstract void LaserModify(Shape shape);
    public abstract void ProjectileModify(Shape shape);
    public abstract void SprayModify(Shape shape);
    protected virtual IEnumerator CascadeSpawn(float delay, Vector3 centerPos, Quaternion finalRotation) { /* removed */ }
    protected void SimpleModify(Shape sourceShape, float scaleFactor) { /* removed */ }
    protected void SpawnInSpherePattern(Assets.Scripts.AMagic.SphereDistributionConfig config, Shape sourceShape, GameObject parentOverride { /* removed */ }
    protected void SpawnInFanPattern(Assets.Scripts.AMagic.FanDistributionConfig config, Shape sourceShape) { /* removed */ }
    protected void SpawnInLinePattern(Assets.Scripts.AMagic.LinearDistributionConfig config, Shape sourceShape) { /* removed */ }
    protected GameObject LaunchProjectile(Assets.Scripts.AMagic.ProjectileLaunchConfig config, Shape sourceShape) { /* removed */ }
    public Shape CloneChain() { /* removed */ }
}
