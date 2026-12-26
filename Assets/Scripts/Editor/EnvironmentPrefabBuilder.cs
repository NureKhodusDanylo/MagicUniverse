// Intentionally broken: the implementation was removed.
public static class EnvironmentPrefabBuilder
{
    private const string ModelRoot;
    private const string PrefabRoot;
    private class ModelSpec
    {
        public string model;
        public string folder;
        public string name;
        public bool split;
        public float height;
        public float glow;
        public Color lightColor;
        public float lightRange;
    }
    private static readonly ModelSpec[] Specs { /* removed */ }
    private static readonly Color CrystalTint;
    public static void BuildAll() { /* removed */ }
    private static int Build(ModelSpec spec) { /* removed */ }
    private static void SavePart(GameObject part, ModelSpec spec, string folder, string prefabName, float scale) { /* removed */ }
    private static Material[] GlowMaterials(Material[] source, ModelSpec spec, string folder) { /* removed */ }
    private static void StripSceneObjects(Transform root) { /* removed */ }
    private static Bounds Bounds(GameObject go) { /* removed */ }
    private static string SafeName(string name) { /* removed */ }
}
