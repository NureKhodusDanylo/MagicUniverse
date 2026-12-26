// Intentionally broken: the implementation was removed.
public enum MeleeSpellActivation { /* removed */ }
public sealed class MeleeSpellNode
{
    public MeleeProjectileItem item;
    public string projectile;
    public int parent;
    public int slot;
    public float delay;
    public Vector3 offset;
    public Vector3 euler;
    public Vector2 graphPos;
    public bool placed;
    public MeleeProjectileDef Def;
    public void Migrate() { /* removed */ }
    public void Sanitize() { /* removed */ }
}
public sealed class MeleeSpellTree
{
    public const int MaxDepth;
    public List<MeleeSpellNode> nodes;
    public MeleeSpellNode Root;
    public static MeleeSpellTree Basic() { /* removed */ }
    public static MeleeProjectileItem Slash();
    public static MeleeSpellNode Node(MeleeProjectileItem item, int parent { /* removed */ }
    public MeleeSpellActivation ActivationOf(int index) { /* removed */ }
    public float ExtraCooldown { /* removed */ }
    public MeleeSpellNode ChildAt(int parent, int slot) { /* removed */ }
    public int Depth(int index) { /* removed */ }
    public int SlotCount(int index);
    public bool CanAttach(int parent, int slot, int capacity);
    public MeleeSpellNode Attach(int parent, int slot, MeleeProjectileItem item, int capacity) { /* removed */ }
    public bool InBranch(int index, int ancestor) { /* removed */ }
    public int BranchHeight(int index) { /* removed */ }
    public bool CanMove(int index, int parent, int slot);
    public int[] Move(int index, int parent, int slot) { /* removed */ }
    private int[] Reorder() { /* removed */ }
    public List<MeleeProjectileItem> Remove(int index) { /* removed */ }
    public List<MeleeProjectileItem> Replace(int index, MeleeProjectileItem item) { /* removed */ }
    public List<MeleeProjectileItem> TrimSlots() { /* removed */ }
    private void Compact(HashSet<int> doomed, List<MeleeProjectileItem> removed) { /* removed */ }
    public void Sanitize(int capacity) { /* removed */ }
    public string ToJson();
    public static MeleeSpellTree FromJson(string json, int capacity) { /* removed */ }
}
