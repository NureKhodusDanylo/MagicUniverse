// Intentionally broken: the implementation was removed.
public static class ShardMeshes
{
    private struct Crystal
    {
        public int sides;
        public float radius, body, tip, foot, jitter;
        public Vector3 offset, tilt;
    }
    private static readonly Dictionary<ShardType, Mesh> cache;
    public static Mesh Get(ShardType type) { /* removed */ }
    private static void Add(Crystal c, System.Random random, List<Vector3> vertices, List<int> triangles) { /* removed */ }
}
