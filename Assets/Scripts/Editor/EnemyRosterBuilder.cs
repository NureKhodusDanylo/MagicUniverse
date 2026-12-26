// Intentionally broken: the implementation was removed.
public static class EnemyRosterBuilder
{
    public const string PrefabFolder;
    public const string BomberPath;
    public const string MusketeerPath;
    public const string MortarPath;
    public const string RailgunnerPath;
    public const string MagePath;
    public const string WarriorPath;
    public const string SummonerPath;
    private const string RiggedFolder;
    private const string RavenFolder;
    public const string RavenSwordsmanPath;
    public const string RavenRipperPath;
    public const string RavenSummonerPath;
    public const string RavenWalkerPath;
    public const string RavenReaperPath;
    public const string ChainerPath;
    public const string FurryShooterPath;
    public const string FurryBufferPath;
    public const string FrogRipperPath;
    public const string FrogMortarPath;
    public const string FrogCasterPath;
    public const string FrogFolder;
    public const string SkeletonSummonerPath;
    public const string SkeletonArcherPath;
    private const string ArrowPath;
    public const string GoblinAlchemistPath;
    public const string GoblinBufferPath;
    public const string GoblinChainerPath;
    private const string GoblinHealFlaskPath;
    private const string GoblinShieldFlaskPath;
    private const string FlaskPath;
    private const string HealFlaskPath;
    private const string ShieldFlaskPath;
    private const string MeleePath;
    private const string ControllerFolder;
    private const string FormationFolder;
    private const string EnemyLayer;
    private sealed class Layout
    {
        public string name;
        public float bodyRadius;
        public float followRadius;
        public float maxHP;
        public float speedScale;
        public EnemyFormationSettings movement;
        public bool flying;
        public float cruiseHeight;
        public float size;
    }
    public static void Build() { /* removed */ }
    public static void BuildFurries() { /* removed */ }
    public static void BuildGolems() { /* removed */ }
    public static void BuildGoblins() { /* removed */ }
    public static void InstallTestArena() { /* removed */ }
    public static void EnsureLayers() { /* removed */ }
    private static void ApplyLayers(string prefabPath) { /* removed */ }
    private static void ApplyLayers(GameObject root) { /* removed */ }
    private static GameObject CreateBase(Layout layout, out GameObject model) { /* removed */ }
    private static void Finish<TManager, TAnimation>(GameObject root, GameObject model, Layout layout, Weapon weapon, string weaponField, Animator animator) where TManager : EnemyStateManager where TAnimation : EnemyAnimationController { /* removed */ }
    private static GameObject Save(GameObject root, string path) { /* removed */ }
    private const float GolemBomberSpeed;
    private static GameObject BuildBomber() { /* removed */ }
    private static GameObject BuildMusketeer() { /* removed */ }
    private const float MusketeerRunSpeed;
    private const float MusketeerAimSpeed;
    private const float MageRunSpeed;
    private static void ExtraState(Animator animator, string trigger, string stateName, AnimationClip clip, float speed) { /* removed */ }
    private static void StartAt(Animator animator, string stateName, float offset) { /* removed */ }
    private static void RaiseTime(Animator animator, string trigger, float seconds) { /* removed */ }
    private const string IdleClip;
    private const string WalkClip;
    private const string RunClip;
    private const string DeathClip;
    private const string CastAreaClip;
    private const int GroundAndProps;
    private static GameObject BuildMortar() { /* removed */ }
    private static GameObject BuildRailgunner() { /* removed */ }
    private static GameObject BuildMage() { /* removed */ }
    private static void ManaZone(string zonePath) { /* removed */ }
    private static GameObject ManaCrystals() { /* removed */ }
    private static void SmokeZone(string zonePath, float tick) { /* removed */ }
    private static GameObject BuildWarrior() { /* removed */ }
    private static void ArmAxe(GameObject root, Animator animator, Transform model) { /* removed */ }
    private static GameObject BuildSummoner() { /* removed */ }
    private static GameObject BuildRavenSwordsman() { /* removed */ }
    private static GameObject BuildRavenRipper() { /* removed */ }
    private static GameObject RavenSmoke() { /* removed */ }
    private static GameObject BuildRavenSummoner() { /* removed */ }
    private static GameObject BuildRavenWalker() { /* removed */ }
    private static GameObject BuildSkeletonSummoner() { /* removed */ }
    private const string SkeletonSummonerFolder;
    private const float SkeletonSummonerScale;
    private static GameObject BuildSkeletonArcher() { /* removed */ }
    private const string SkeletonArcherFolder;
    private const float SkeletonArcherScale;
    public static float SkeletonArcherYaw;
    public static Vector3 SkeletonArcherShootPoint;
    private static GameObject ArrowProjectile() { /* removed */ }
    private static GameObject BuildGoblinAlchemist() { /* removed */ }
    private const float NewEnemySize;
    private const string GoblinAlchemistFolder;
    private const float GoblinAlchemistScale;
    public static Vector3 GoblinAlchemistShootPoint;
    private static GameObject FlaskProjectile() { /* removed */ }
    private static void FlaskModel(GameObject shell, Material potion) { /* removed */ }
    private static Material PotionMaterial(string name, Color color, float glow) { /* removed */ }
    private static GameObject GlassShards();
    private static GameObject GlassShards(string name, Color glass, Color flash) { /* removed */ }
    private static GameObject SupportFlaskProjectile(string path, SupportFlask.Effect effect, Color color, string onlyNamePrefix { /* removed */ }
    private static GameObject PoisonCloud() { /* removed */ }
    private const string SkeletonSummonerMaterials;
    private static Material Glowing(Material source, string name, float strength, string modelFolder { /* removed */ }
    private static Material EffectMaterial(string name, string shader) { /* removed */ }
    private static void SetStateSpeed(Animator animator, string stateName, float speed) { /* removed */ }
    private static GameObject BuildRavenReaper() { /* removed */ }
    private static GameObject BuildChainer() { /* removed */ }
    private const string FurryFolder;
    private static readonly (string name, int first, int last, bool loop)[] FurryCuts { /* removed */ }
    private static Animator FurryModel(GameObject model, string name, Dictionary<string, (Color color, float glow)> paint) { /* removed */ }
    private static GameObject BuildFurryShooter() { /* removed */ }
    private static readonly string[] SabreMaterials { /* removed */ }
    private static void SabreEnds(Animator animator, out Transform bladeRoot, out Transform bladeTip) { /* removed */ }
    private static void CutSabre(Animator animator, string meshPath) { /* removed */ }
    private static void RigLongGun(GameObject gun, float length, out Transform grip, out Transform foreGrip, out Transform muzzle) { /* removed */ }
    private static GameObject BuildFurryBuffer() { /* removed */ }
    private const string GoblinModelPath;
    private const float GoblinModelScale;
    private const float GoblinHeight;
    private const float GoblinSize;
    private static Animator GoblinModel(GameObject model, string name, float groundSpeed, float releaseDelay) { /* removed */ }
    private static void GoblinDagger(Animator animator, float length) { /* removed */ }
    private const string GoblinNames;
    private static GameObject BuildGoblinBuffer() { /* removed */ }
    private static GameObject BuildGoblinChainer() { /* removed */ }
    public static string FrogModelPath { /* removed */ }
    private const string ThrowClip;
    private const string FrogShellPath;
    private const float FrogHeight;
    private const string FrogHealFlaskPath;
    private const string FrogShieldFlaskPath;
    public static bool BuildingFrogs { /* removed */ }
    private static GameObject frogRig;
    public static void BuildFrogs() { /* removed */ }
    private static Animator FrogModel(GameObject parent, float height, out bool humanoid) { /* removed */ }
    private static Transform FrogHand(GameObject model, Animator animator, bool humanoid, float height) { /* removed */ }
    private static float FrogRunSpeed(Animator animator, bool humanoid, float groundSpeed);
    private static GameObject FrogBurst();
    private static void FrogDeath(GameObject root) { /* removed */ }
    private const float FrogRipperSpeed;
    private static EnemyFormationSettings PacedMovement(string name, float preferredDistance, float moveSpeed, float tolerance, float separation, float returnTime) { /* removed */ }
    private static GameObject BuildFrogRipper() { /* removed */ }
    private static GameObject BuildFrogMortar() { /* removed */ }
    private static GameObject FrogShell() { /* removed */ }
    private static GameObject BuildFrogCaster() { /* removed */ }
    private static void ArmLayer(Animator animator, string layerName, string modelPath, string clipName, string limbRoot) { /* removed */ }
    private static Material ChainLinkMaterial(string folder, string name, Material source, Color fallback) { /* removed */ }
    private static Material EffectMaterialIn(string folder, string name, string shader) { /* removed */ }
    private static EnemyFormationSettings CloseRing(string name, float ringRadius, float preferredDistance) { /* removed */ }
    private static Animator RavenModel(GameObject parent, string variant, float scale, string attackState { /* removed */ }
    private static Animator ClipModel(GameObject parent, string modelPath, float scale, float lift, string controller, (string name, int first, int last, bool loop)[] cuts, string idle, string run, string attackState) { /* removed */ }
    private static readonly string[] HumanBones { /* removed */ }
    private static Animator RiggedModel(GameObject parent, string name, float scale) { /* removed */ }
    private static void Hold(Animator animator, string handBone, string forearmBone, string propPath, float gripOffset, float size) { /* removed */ }
    private static Animator HumanModel(GameObject parent, string modelPath, float scale) { /* removed */ }
    public static Vector3 MusketPosition;
    public static Vector3 MusketRotation;
    public static float MusketScale;
    private static Avatar Humanoid(string modelPath) { /* removed */ }
    private static AnimationClip Clip(string modelPath);
    private static AnimationClip HumanLoop(string modelPath) { /* removed */ }
    private const float GolemScale;
    private const string RifleClip;
    private const string RailgunPath;
    private static AnimationClip InPlaceLoop(string modelPath) { /* removed */ }
    private static GameObject Railgun(GameObject root, Animator animator) { /* removed */ }
    private static readonly Vector3 RailgunButt;
    private static readonly Vector3 RailgunGrip;
    private static GameObject RailgunAsset() { /* removed */ }
    private static Material GunMaterial(string name, Color color, float metallic, float smoothness, Color emission) { /* removed */ }
    private static Mesh BlockMesh(string name, params List<(Vector3 center, Vector3 size)>[] groups) { /* removed */ }
    private const string SwordRunClip;
    private const string GolemRunPath;
    private static AnimationClip GolemRun() { /* removed */ }
    private static bool IsArmCurve(string property);
    private static float StepPhase(AnimationClip clip) { /* removed */ }
    private static float RunSpeedFor(Animator animator, AnimationClip clip, float groundSpeed) { /* removed */ }
    private static GolemCrumble Crumble(GameObject root) { /* removed */ }
    private static AnimationClip Loop(AnimationClip clip) { /* removed */ }
    private static AnimatorController Controller(string name, AnimationClip idle, float idleSpeed, AnimationClip run, float runSpeed, AnimationClip attack, float attackSpeed, AnimationClip death, float deathSpeed, string attackState { /* removed */ }
    private static GameObject IceExplosion(float radius) { /* removed */ }
    private static Transform MuzzleOf(GameObject gun, Vector3 aim) { /* removed */ }
    private static GameObject Effect<T>(string name) where T : Component { /* removed */ }
    private static EnemyFormationSettings Movement(string name, float preferredDistance, float moveSpeed, float tolerance, float separation, float returnTime) { /* removed */ }
    private static void Register(GameObject prefab, string role, float weight, Vector2Int squadSize, float hp, float hpPerLevel, float damage, float damagePerLevel, bool canForm { /* removed */ }
    private static GameObject Child(GameObject parent, string name) { /* removed */ }
    private static void Sensor(GameObject root, string name, float radius, Vector3 center) { /* removed */ }
    private static void Set(Object target, string field, object value) { /* removed */ }
}
