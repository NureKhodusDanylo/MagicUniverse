// Intentionally broken: the implementation was removed.
public enum CastleRoomKind { /* removed */ }
public enum CastleRoomCategory { /* removed */ }
public enum CastleRoomArchetype { /* removed */ }
public enum CastleRoomReward { /* removed */ }
public enum CastleLinkGate { /* removed */ }
public static class CastleLayout
{
    public const float CorridorWidth;
    public const float WallHeight;
    public const float CellPitch;
    public class Room
    {
        public Vector3 center;
        public float width, length;
        public Vector2Int cell;
        public CastleRoomKind kind;
        public CastleRoomArchetype archetype;
        public CastleRoomReward reward;
        public int branch;
        public bool[] doors;
        public int decor;
        public bool Mandatory;
        public CastleRoomCategory Category;
        public Rect Footprint;
        public Vector3 Socket(int side);
    }
    public class Link
    {
        public int from, to;
        public Vector3 start, end;
        public int side;
        public CastleLinkGate gate;
        public ShardType spell;
    }
    public class Shortcut
    {
        public int from, to;
    }
    public sealed class Plan
    {
        public int seed;
        public Room[] rooms;
        public Link[] links;
        public Shortcut[] shortcuts;
        public int hub, antechamber, boss;
        public int MandatoryCount { /* removed */ }
        public string Signature;
    }
    static readonly (CastleRoomArchetype type,int weight)[] Weights { /* removed */ }
    public static readonly CastleRoomArchetype[] Combat { /* removed */ }
    public static readonly CastleRoomArchetype[] Navigation { /* removed */ }
    public static readonly CastleRoomArchetype[] Puzzle { /* removed */ }
    public static CastleRoomCategory CategoryOf(CastleRoomArchetype a);
    public static Vector3 Direction(int side) { /* removed */ }
    static readonly Vector2Int[] Steps { /* removed */ }
    static int SideOf(Vector2Int delta);
    public static Plan Create(int seed) { /* removed */ }
    static Plan TryCreate(int seed, System.Random rng) { /* removed */ }
    static void Connect(List<Room> rooms,List<Link> links,int from,int to) { /* removed */ }
    static void AssignChallenges(List<Room> rooms,System.Random rng) { /* removed */ }
    static void Shuffle<T>(IList<T> list,System.Random rng) { /* removed */ }
    public static int StableSeed(string identity) { /* removed */ }
    public static int AttemptSeed(string castleId,int attempt);
}
