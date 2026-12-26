// Intentionally broken: the implementation was removed.
public static class LowPolyKitBuilder
{
    public const string ModelFolder;
    public const string MaterialFolder;
    public const string PrefabFolder;
    const float DefaultSmoothness;
    const float EmissionScale;
    const string ImportTag;
    const float NearHeight;
    const string MillBiome;
    static readonly Vector3 MillHub;
    const float MillTilt;
    const float MillTrimHeight;
    const int AtlasCells;
    static string ToolFolder;
    sealed class Entry
    {
        public string name;
        public string biome;
        public string ru;
        public string kind;
        public bool solid;
        public int tris;
        public float[] size;
        public string[] materials;
        public string fbx;
        public string far;
        public string[] farMaterials;
    }
    sealed class Manifest
    {
        public Entry[] models;
    }
    sealed class Swatch
    {
        public Color color;
        public float emit, metal, smooth;
    }
    public static void BuildAll() { /* removed */ }
    static Manifest LoadManifest() { /* removed */ }
    static Dictionary<string, Swatch> LoadPalette() { /* removed */ }
    static float Number(string body, string key, float fallback) { /* removed */ }
    public static void BuildMill() { /* removed */ }
    static bool ComposeMill(Manifest manifest) { /* removed */ }
    static Material BuildAtlas(Dictionary<string, Swatch> palette) { /* removed */ }
    static Texture2D AtlasTexture(string name, Color[] cells, bool srgb) { /* removed */ }
    static Dictionary<string, Material> BuildMaterials(Dictionary<string, Swatch> palette, Manifest manifest) { /* removed */ }
    static void SetSurface(Material mat, bool glass) { /* removed */ }
    static void ConfigureImporter(string fbx, string[] used, Dictionary<string, Material> materials) { /* removed */ }
    static bool RemapsMatch(ModelImporter importer, string[] used, Dictionary<string, Material> materials) { /* removed */ }
    public static void RebuildMaterials() { /* removed */ }
    static bool BuildPrefab(Entry e) { /* removed */ }
    static GameObject Place(GameObject model, string name, Transform parent, bool treasure, bool fine) { /* removed */ }
    static void EnsureFolder(string path) { /* removed */ }
}
