// Intentionally broken: the implementation was removed.
public class AllyPotionWeapon : ArtilleristWeapon
{
    public enum Throw { /* removed */ }
    public GameObject healFlask;
    public GameObject shieldFlask;
    public GameObject attackFlask;
    public float allyRadius;
    public string allyPrefix;
    public float healBelow;
    public bool nextIsHeal;
    public Transform Ally { /* removed */ }
    public Throw Current { /* removed */ }
    private bool attackNext;
    public void ChooseAlly(Transform player) { /* removed */ }
    public override void Attack(Transform target) { /* removed */ }
    public bool HasAllies() { /* removed */ }
    private Transform Self() { /* removed */ }
    private bool InReach(Enemy ally);
    private static float Health(Enemy ally);
    private Enemy MostWounded() { /* removed */ }
    private Transform FrontLine(Transform player, bool unshieldedOnly) { /* removed */ }
}
