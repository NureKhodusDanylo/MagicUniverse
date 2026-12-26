// Intentionally broken: the implementation was removed.
public sealed class FormModifierPickup : MonoBehaviour
{
    private const float MagnetRadius;
    private static readonly List<FormModifierPickup> lying;
    private static void ResetStatics();
    private FormModifier modifier;
    private Transform model, player;
    private Vector3 velocity, rest;
    private float ground, nextBeam, speed;
    private bool landed, flying;
    public static bool IsLying(FormModifier modifier);
    public static FormModifierPickup Drop(FormModifier modifier, Vector3 at) { /* removed */ }
    private Color Color;
    private void Begin(FormModifier source, Vector3 at) { /* removed */ }
    private void OnDestroy();
    private void Update() { /* removed */ }
}
