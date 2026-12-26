// Intentionally broken: the implementation was removed.
public static class FrogAutoRig
{
    private static readonly string[] Trunk { /* removed */ }
    public static string RigFolder(string modelPath);
    public static string RigPath(string modelPath);
    public static GameObject Build(string modelPath) { /* removed */ }
    private struct Part
    {
        public Mesh mesh;
        public Material[] materials;
        public Matrix4x4 bake;
        public Bounds bounds;
    }
    private static GameObject Rig(string modelPath, GameObject source) { /* removed */ }
    public static T Persist<T>(T fresh, string path) where T : Object { /* removed */ }
    public static Mesh RigMesh(string modelPath);
    public static Avatar RigAvatar(string modelPath);
    private static BoneWeight Pack(Dictionary<string, float> weights, System.Func<string, int> index) { /* removed */ }
    private class Shape
    {
        public Vector3 hips, spine, chest, neck, head, mouth;
        public Vector3[] hip;
        public Vector3[] shoulder;
        private readonly float bottom, height, middle, depth, waist, blend, armBottom, armTop;
        public Shape(Vector3[] vertices) { /* removed */ }
        private float Up(Vector3 v);
        private float Out(Vector3 v);
        private Vector3 At(float x, float up, float z);
        public Dictionary<string, float> Weigh(Vector3 v) { /* removed */ }
        private void Chain(Dictionary<string, float> weights, float along, string[] chain, float[] joints, float share) { /* removed */ }
        private static void Add(Dictionary<string, float> weights, string bone, float weight) { /* removed */ }
        private static Vector3 Average(IEnumerable<Vector3> points) { /* removed */ }
        private static float Percentile(IEnumerable<float> values, float at, float fallback { /* removed */ }
    }
}
