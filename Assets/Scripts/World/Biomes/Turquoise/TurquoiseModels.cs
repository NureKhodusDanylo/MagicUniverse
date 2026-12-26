// Intentionally broken: the implementation was removed.
public sealed class TurquoiseModels : ScriptableObject
{
    public const string ResourcePath;
    public GameObject lighthouse;
    public GameObject pier, rowboat, crowNest, sunkenColumn, templeArch, wishingWell, colossusHand, fishRack, giantShell;
    public GameObject signpost, stiltHut, walkway, stoneLantern, amphoras;
    public GameObject reeds;
    public List<GameObject> trees;
    public SO_GrassSettings grass;
    private static TurquoiseModels loaded;
    public static TurquoiseModels Load();
    public static void Dress(GenerateEnvironmental generator) { /* removed */ }
    internal static Tier Make(string name, List<GameObject> prefabs, float density, int few, int many, float groupRadius, float spacing, float small, float big, float align { /* removed */ }
    internal static Tier Tinted(Tier tier, Color color, float jitter) { /* removed */ }
}
