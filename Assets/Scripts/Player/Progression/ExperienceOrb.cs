// Intentionally broken: the implementation was removed.
public sealed class ExperienceOrb : MonoBehaviour
{
    private static readonly List<ExperienceOrb> live;
    private MageProgression owner;
    private int value;
    private Vector3 start, resting;
    private float age, phase, speed;
    private bool attracted, collected;
    private MageVfx visual, halo;
    private TrailRenderer trail;
    private Camera cameraRef;
    private static void ResetStatics();
    public static void Spawn(MageProgression recipient, Vector3 position, int reward) { /* removed */ }
    private void Update() { /* removed */ }
    private void Retire() { /* removed */ }
    private void OnDestroy();
}
