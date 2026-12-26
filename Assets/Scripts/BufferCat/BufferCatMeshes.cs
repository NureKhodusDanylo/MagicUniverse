// Intentionally broken: the implementation was removed.
public static class BufferCatMeshes
{
    sealed class Soup
    {
        readonly List<Vector3> v;
        readonly Vector3 center;
        public Soup(Vector3 center) { /* removed */ }
        public void Tri(Vector3 a, Vector3 b, Vector3 c) { /* removed */ }
        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d) { /* removed */ }
        public Mesh ToMesh(string name) { /* removed */ }
    }
    public static Mesh Box(string name);
    public static Mesh Taper(string name, float topScale) { /* removed */ }
    public static Mesh Spike(string name) { /* removed */ }
    public static Mesh Prism(string name, int sides, float topScale { /* removed */ }
    public static Mesh Ico(string name, int subdivisions { /* removed */ }
}
