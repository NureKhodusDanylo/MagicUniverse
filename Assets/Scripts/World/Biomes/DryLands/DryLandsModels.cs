// Intentionally broken: the implementation was removed.
public sealed class DryLandsModels : ScriptableObject
{
    public const string ResourcePath;
    public GameObject pyramid;
    public GameObject obelisk, wormSkull, rib, hoodoo, reeds;
    public List<GameObject> cacti;
    public SO_GrassSettings duneGrass;
    public List<GameObject> acacias;
    public List<GameObject> crystals;
    public SO_GrassSettings fieldGrass;
    private static DryLandsModels loaded;
    public static DryLandsModels Load();
    public static void Dress(GenerateEnvironmental generator) { /* removed */ }
}
