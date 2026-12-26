// Intentionally broken: the implementation was removed.
public sealed class MeleeLootChest : MonoBehaviour, IInteractable
{
    private const string OpenedPrefsKey;
    private const float OpenRadius;
    private static HashSet<string> opened;
    private static Material wood, metal, glow;
    private string key;
    private bool ornate, isOpen;
    private int seed;
    private Transform lid, crystal;
    private MeshRenderer beacon;
    private MaterialPropertyBlock beaconBlock;
    private Light lamp;
    private float openedAt, lidAngle;
    private Color tint;
    private InteractMenuAnimManager menu;
    InteractMenuAnimManager IInteractable.interactMenuAnimManager { /* removed */ }
    public string Key;
    public bool IsOpen;
    public static bool WasOpened(string chestKey) { /* removed */ }
    public static MeleeLootChest Spawn(Vector3 position, Quaternion rotation, string chestKey, float roll) { /* removed */ }
    public static void ForgetOpened() { /* removed */ }
    private static void LoadOpened() { /* removed */ }
    private static void RememberOpened(string chestKey) { /* removed */ }
    private void Build() { /* removed */ }
    private void BuildBeacon(float height) { /* removed */ }
    private static void Box(Transform parent, string name, Vector3 position, Vector3 size, Material material) { /* removed */ }
    private static void EnsureMaterials() { /* removed */ }
    private void Update() { /* removed */ }
    public void Interact() { /* removed */ }
}
public sealed class MeleeChestCrystal : MonoBehaviour
{
    private MeleeSpellVisual visual;
    public void Bind(MeleeSpellVisual target);
    private void LateUpdate() { /* removed */ }
}
