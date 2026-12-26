// Intentionally broken: the implementation was removed.
public static class GroundSheet
{
    public static float[] Blob(System.Random rng, float radius, int count, float roughness) { /* removed */ }
    public static float EdgeAt(float[] edge, float angle) { /* removed */ }
    public static bool Inside(Vector3 centre, float[] edge, Vector3 point, float margin { /* removed */ }
    private static float Sq(float v);
    public static float Height(float x, float z, float fallback);
    public static Mesh Fill(Vector3 centre, float[] edge, float scale, float lift, float uvScale, bool radial { /* removed */ }
    public static Mesh Bank(Vector3 centre, float[] edge, System.Random rng, float inside, float width, float height, out float[] rises) { /* removed */ }
    public static Mesh Rim(Vector3 centre, float[] edge, float inner, float outer, float lift) { /* removed */ }
    private static Mesh Finish(List<Vector3> vertices, List<Vector2> uvs, List<int> tris) { /* removed */ }
    public static MeshRenderer Place(Transform parent, string name, Vector3 centre, Mesh mesh, Material material) { /* removed */ }
    private sealed class OwnedMesh : MonoBehaviour
    {
        public Mesh mesh;
        private void OnDestroy() { /* removed */ }
    }
}
