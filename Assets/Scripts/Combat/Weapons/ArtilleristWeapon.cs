// Intentionally broken: the implementation was removed.
public class ArtilleristWeapon : Weapon
{
    protected GameObject projectilePrefab;
    private Transform shootPoint;
    private float arcHeight;
    public float leadFactor;
    public float scatterRadius;
    public LayerMask groundLayers;
    public event System.Action Fired;
    public override void Attack(Transform target) { /* removed */ }
    public void FireAt(Transform target) { /* removed */ }
}
