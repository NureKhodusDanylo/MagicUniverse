// Intentionally broken: the implementation was removed.
public enum CastleRoomStyle { /* removed */ }
public static class CastleRoomDressing
{
    static readonly Color Bone;
    static readonly Color[] BookColors { /* removed */ }
    static readonly Color[] GlassColors { /* removed */ }
    public static CastleRoomStyle StyleOf(CastleLayout.Room room) { /* removed */ }
    public static string Title(CastleRoomStyle s) { /* removed */ }
    public static bool Floor(CastleRoomGenerator g,Transform root,CastleLayout.Room room,CastleRoomStyle style,System.Random rng) { /* removed */ }
    static void Tiles(CastleRoomGenerator g,Transform parent,float w,float l,float size,Func<int,int,Material> pick,System.Random jitter { /* removed */ }
    static void Rug(CastleRoomGenerator g,Transform parent,Vector3 at,Vector2 size,Material cloth) { /* removed */ }
    static void Ring(CastleRoomGenerator g,Transform parent,float radius,float thickness,Material m) { /* removed */ }
    static void CompassRose(CastleRoomGenerator g,Transform parent) { /* removed */ }
    public static bool WallSlot(CastleRoomGenerator g,Transform wall,float along,int n,CastleRoomStyle style,System.Random rng) { /* removed */ }
    static void Brighten(GameObject brazier,Color color) { /* removed */ }
    static void Lamp(CastleRoomGenerator g,Transform parent,Vector3 at,Color color,float strength) { /* removed */ }
    static void Bookshelf(CastleRoomGenerator g,Transform s,System.Random rng) { /* removed */ }
    static void Candelabra(CastleRoomGenerator g,Transform s,Vector3 at) { /* removed */ }
    static void BurialNiche(CastleRoomGenerator g,Transform s,System.Random rng) { /* removed */ }
    static void Sarcophagus(CastleRoomGenerator g,Transform s,Vector3 at,System.Random rng) { /* removed */ }
    static void BrokenPillar(CastleRoomGenerator g,Transform s,System.Random rng) { /* removed */ }
    static void Chains(CastleRoomGenerator g,Transform s,Vector3 top,int links) { /* removed */ }
    static void WatchingEyes(CastleRoomGenerator g,Transform s,Vector3 at) { /* removed */ }
    static void Painting(CastleRoomGenerator g,Transform s,System.Random rng) { /* removed */ }
    static void Bust(CastleRoomGenerator g,Transform s,Vector3 at,System.Random rng) { /* removed */ }
    static void WallBlades(CastleRoomGenerator g,Transform s,System.Random rng) { /* removed */ }
    static void OrganPipes(CastleRoomGenerator g,Transform s,System.Random rng) { /* removed */ }
    static void WeaponRack(CastleRoomGenerator g,Transform s,System.Random rng) { /* removed */ }
    static void Shield(CastleRoomGenerator g,Transform s,Vector3 at,System.Random rng) { /* removed */ }
    static void TrophyPike(CastleRoomGenerator g,Transform s,System.Random rng) { /* removed */ }
    static void StainedGlass(CastleRoomGenerator g,Transform s,System.Random rng) { /* removed */ }
    static void Bench(CastleRoomGenerator g,Transform s,Vector3 at) { /* removed */ }
    static void Plant(CastleRoomGenerator g,Transform s,Vector3 at,System.Random rng) { /* removed */ }
    static void PotionShelf(CastleRoomGenerator g,Transform s,System.Random rng) { /* removed */ }
    static void Barrels(CastleRoomGenerator g,Transform s,Vector3 at,System.Random rng) { /* removed */ }
    static void Lantern(CastleRoomGenerator g,Transform s,Vector3 at) { /* removed */ }
    static void CandleCluster(CastleRoomGenerator g,Transform s,Vector3 at,System.Random rng) { /* removed */ }
    static void SkullPile(CastleRoomGenerator g,Transform s,Vector3 at,System.Random rng) { /* removed */ }
    static void TornBanner(CastleRoomGenerator g,Transform s,Vector3 at) { /* removed */ }
    static void CoinPile(CastleRoomGenerator g,Transform s,Vector3 at,System.Random rng) { /* removed */ }
    static void Urn(CastleRoomGenerator g,Transform s,Vector3 at,System.Random rng) { /* removed */ }
    static void GemStand(CastleRoomGenerator g,Transform s,Vector3 at,System.Random rng) { /* removed */ }
    public static void Dress(CastleRoomGenerator g,Transform root,CastleLayout.Room room,CastleRoomStyle style,System.Random rng) { /* removed */ }
    static void ReadingTable(CastleRoomGenerator g,Transform d,Vector3 at,System.Random rng) { /* removed */ }
    static void Globe(CastleRoomGenerator g,Transform d,Vector3 at) { /* removed */ }
    static void ScrollPile(CastleRoomGenerator g,Transform d,Vector3 at,System.Random rng) { /* removed */ }
    static void Chandelier(CastleRoomGenerator g,Transform d,Vector3 at) { /* removed */ }
    static void Chime(CastleRoomGenerator g,Transform d,Vector3 top,System.Random rng) { /* removed */ }
    static void Arena(CastleRoomGenerator g,Transform d,float radius,Material sand) { /* removed */ }
    static void Dummy(CastleRoomGenerator g,Transform d,Vector3 at) { /* removed */ }
    static void MageStatue(CastleRoomGenerator g,Transform d,Vector3 at) { /* removed */ }
    static void GuardianStatue(CastleRoomGenerator g,Transform d,Vector3 at,float yaw) { /* removed */ }
}
public sealed class CastleSwing : MonoBehaviour
{
    public float phase, angle;
    void Update();
}
