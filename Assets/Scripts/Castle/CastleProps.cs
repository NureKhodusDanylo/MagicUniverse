// Intentionally broken: the implementation was removed.
public enum CastleServiceKind { /* removed */ }
static class CastlePlayer
{
    static Transform cached;
    public static Transform Transform { /* removed */ }
    public static Player Player;
    public static bool Near(Vector3 position,float radius);
    public static bool Ready;
}
public static class CastleKitIcons
{
    public static void Reward(CastleRoomGenerator kit,Transform icon,CastleRoomReward reward) { /* removed */ }
    public static void Boss(CastleRoomGenerator kit,Transform icon) { /* removed */ }
    public static void Chest(CastleRoomGenerator kit,Transform icon) { /* removed */ }
    public static void Curse(CastleRoomGenerator kit,Transform icon) { /* removed */ }
    public static void Crown(CastleRoomGenerator kit,Transform icon) { /* removed */ }
}
public static class CastlePrompt
{
    public static readonly Color Gold;
}
public sealed class CastleSpin : MonoBehaviour
{
    void Update();
}
public sealed class CastleBob : MonoBehaviour
{
    Vector3 origin;
    void Start();
    void Update();
}
public sealed class CastleGrate : MonoBehaviour
{
    CastleRoomGenerator generator;
    int room;
    Transform bars;
    BoxCollider barrier;
    float height;
    public void Configure(CastleRoomGenerator g,int r,Transform b,BoxCollider c) { /* removed */ }
    void Update() { /* removed */ }
}
public sealed class CastleKeyDoor : MonoBehaviour
{
    Transform left,right;
    BoxCollider barrier;
    bool open;
    public void Configure(Transform l,Transform r,BoxCollider b) { /* removed */ }
    void Update() { /* removed */ }
    public bool IsOpen;
    public bool TryUnlock() { /* removed */ }
}
public static class CastleDoorMotion
{
    public static IEnumerator Open(Transform left,Transform right,Collider barrier) { /* removed */ }
}
public sealed class CastleBossGate : MonoBehaviour
{
    CastleRoomGenerator generator;
    Transform left,right;
    BoxCollider barrier;
    Renderer[] seals;
    Material lit;
    bool open;
    public int Lit { /* removed */ }
    public bool IsOpen;
    public void Configure(CastleRoomGenerator g,Transform l,Transform r,BoxCollider b,Renderer[] s,Material litMaterial) { /* removed */ }
    void Update() { /* removed */ }
}
public sealed class CastleShortcut : MonoBehaviour
{
    static readonly Dictionary<int,Transform> arrivals;
    CastleRoomGenerator generator;
    int sourceRoom, target;
    Renderer veil;
    bool alwaysOpen;
    float cooldown;
    public static void RegisterArrival(int room,Transform point);
    public void Configure(CastleRoomGenerator g,CastleLayout.Room room,int to,Renderer v,bool open) { /* removed */ }
    bool Active { /* removed */ }
    void Update() { /* removed */ }
    public int Target;
    public bool IsActive;
    public void Travel() { /* removed */ }
}
public sealed class CastleServiceProp : MonoBehaviour
{
    public const int GiftPrice;
    CastleRoomGenerator generator;
    CastleServiceKind kind;
    Renderer accent;
    bool used, boughtGift;
    public void Configure(CastleRoomGenerator g,CastleServiceKind k,Renderer a) { /* removed */ }
    public CastleServiceKind Kind;
    void Update() { /* removed */ }
    void Prompt() { /* removed */ }
    public bool Use(bool alternative) { /* removed */ }
    void OpenTreasure() { /* removed */ }
    void Dim() { /* removed */ }
}
public sealed class CastleRewardPickup : MonoBehaviour
{
    CastleRoomReward reward;
    System.Action onTaken;
    bool taken;
    public static CastleRewardPickup Spawn(CastleRoomGenerator kit,Transform parent,Vector3 local,CastleRoomReward reward,System.Action taken { /* removed */ }
    public static CastleRewardPickup SpawnCustom(CastleRoomGenerator kit,Transform parent,Vector3 local,Material material,System.Action taken) { /* removed */ }
    void Update() { /* removed */ }
}
public sealed class CastleResourceNode : MonoBehaviour
{
    public enum Kind { /* removed */ }
    Kind kind;
    Renderer[] parts;
    bool taken;
    public void Configure(Kind k,Renderer[] renderers) { /* removed */ }
    void Update() { /* removed */ }
    public Kind Type;
    public bool Taken;
    public void Gather() { /* removed */ }
    IEnumerator Fade() { /* removed */ }
}
