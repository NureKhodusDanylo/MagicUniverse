// Intentionally broken: the implementation was removed.
public class CastleRoomGenerator : MonoBehaviour
{
    public Mesh block, octagon;
    public Material stone, edge, dark, wood, gold, carpet, blue;
    public Material[] paving;
    public GameObject pillar, archway, brazier, banner, pedestal, interactionPrompt;
    public GameObject enemyPrefab;
    public GameObject[] npcFigures;
    public Color themeColor;
    public GameObject[] themeDecorations, spellEmblems;
    public Font labelFont;
    public Material labelMaterial;
    public int previewSeed;
    private Transform generated;
    public CastleLayout.Plan Plan { /* removed */ }
    public CastleSpellDoor[] Doors { /* removed */ }
    public CastleRoomEncounter[] Encounters { /* removed */ }
    public CastleBossGate BossGate { /* removed */ }
    public Transform[] RoomRoots { /* removed */ }
    public int Biome { /* removed */ }
    private readonly Dictionary<Color,Material> glowMaterials;
    private void OnEnable();
    private void OnDisable();
    private void RefreshFont(Font font) { /* removed */ }
    public void Generate(int seed) { /* removed */ }
    private Transform BuildRoom(CastleLayout.Room room,int index) { /* removed */ }
    private void BuildRoomFunction(CastleLayout.Room room,int index,Transform root) { /* removed */ }
    private int ReturnSide(CastleLayout.Room room) { /* removed */ }
    public int FarSide(CastleLayout.Room room) { /* removed */ }
    public int EntrySide(CastleLayout.Room room);
    private Transform BuildCorridor(CastleLayout.Link link,int seed,int index,List<CastleSpellDoor> doors) { /* removed */ }
    private void BuildGates(CastleLayout.Link link,Transform root) { /* removed */ }
    private void Grate(Transform corridor,Vector3 position,int room) { /* removed */ }
    private void Leaves(Transform gateRoot,out Transform left,out Transform right) { /* removed */ }
    private void BuildShortcut(CastleLayout.Shortcut shortcut) { /* removed */ }
    private void BuildShortcutArch(Transform root,CastleLayout.Room room,int side,int target,bool alwaysOpen) { /* removed */ }
    private void BuildFountain(Transform root,Vector3 position) { /* removed */ }
    private void BuildService(Transform root,CastleServiceKind kind) { /* removed */ }
    private GameObject NpcFigure() { /* removed */ }
    private void BuildStoreroom(Transform root,CastleLayout.Room room,int index) { /* removed */ }
    private void BuildDoorTorches(Transform parent,float depth) { /* removed */ }
    private void BuildExit(Vector3 position) { /* removed */ }
    private void CarpetPath(Transform room,Vector3 end) { /* removed */ }
    private void Wall(Transform parent,Vector3 center,float width) { /* removed */ }
    public static Mesh Sphere;
    public static Mesh Capsule;
    public static Mesh Cylinder;
    private static Mesh sphere, capsule, cylinder;
    private readonly Dictionary<Color,Material> tintMaterials;
    public Material Tint(Color color) { /* removed */ }
    public Material Glow(Color color) { /* removed */ }
    public Transform New(string name,Transform parent,Vector3 position) { /* removed */ }
    public GameObject Part(Transform parent,string name,Vector3 position,Vector3 scale,Material mat,bool collision { /* removed */ }
    public GameObject Place(GameObject prefab,Transform parent,Vector3 position,Vector3 scale) { /* removed */ }
    public Transform Layout;
}
