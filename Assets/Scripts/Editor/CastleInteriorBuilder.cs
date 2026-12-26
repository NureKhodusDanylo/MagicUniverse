// Intentionally broken: the implementation was removed.
public static class CastleInteriorBuilder
{
    const string Folder;
    static readonly Vector3 LayoutScale;
    static Material stone, edge, dark, wood, gold, carpet, flame, blue;
    static Material[] floor;
    static Mesh block, column, wedge, fire;
    static readonly Dictionary<string, GameObject> modules;
    public static void Build() { /* removed */ }
    static GameObject Part(Transform p,string name,Mesh mesh,Vector3 position,Vector3 scale,Material material,bool collision { /* removed */ }
    static GameObject Place(string name,Transform p,Vector3 position) { /* removed */ }
    static void Module(string name,Action<Transform> make) { /* removed */ }
    static Material Mat(string name,Color color,float emission { /* removed */ }
    static Mesh SaveMesh(string name,Mesh mesh) { /* removed */ }
    static Mesh Prism(Vector2[] polygon,float bottom,float top) { /* removed */ }
    static Mesh ArchMesh() { /* removed */ }
    static Mesh FlameMesh() { /* removed */ }
    static void Face(List<Vector3> v,List<int> t,Vector3 a,Vector3 b,Vector3 c,Vector3 d) { /* removed */ }
    static void Tri(List<Vector3> v,List<int> t,Vector3 a,Vector3 b,Vector3 c) { /* removed */ }
    static Mesh Finish(List<Vector3> v,List<int> t) { /* removed */ }
    internal static void Export(GameObject root,string path,Matrix4x4 basis) { /* removed */ }
}
