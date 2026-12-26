// Intentionally broken: the implementation was removed.
public class SupportEnemyStateManager : RangeEnemyStateManager
{
    public bool sabreFallback;
    private Transform sabreUpperArm, sabreLowerArm, sabreHand;
    private Transform sabreChest;
    private BladeTrail sabreTrail;
    public float sabreReach;
    public float sabreDamageShare;
    public float swingTime;
    public float contact;
    public float sabreCooldown;
    public float charge;
    private AllyPotionWeapon potions;
    private bool fighting, swinging, landed;
    private float nextCheck, swingStart, nextSwing;
    public bool FightsWithSabre;
    protected override void InitStates() { /* removed */ }
    private void OnEnable();
    private void OnDisable() { /* removed */ }
    private void ChooseAlly() { /* removed */ }
    protected override Transform FacingTarget;
    protected override bool CanBeginAttack();
    protected override void FixedUpdate() { /* removed */ }
    public override bool TryGetFollowVelocity(out Vector3 velocity) { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private void PoseCut(float phase) { /* removed */ }
    private static Vector3 Flat(Vector3 v) { /* removed */ }
}
