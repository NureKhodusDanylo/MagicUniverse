// Intentionally broken: the implementation was removed.
public static class CastleFullTest
{
    const string Flag;
    static IEnumerator script;
    static Func<bool> waitUntil;
    static double waitDeadline;
    static string waitLabel;
    static double resumeAt;
    static string report, savedProgress;
    static bool hadProgress;
    static Player player;
    static readonly Func<float,float> Shield;
    static int gifts;
    static CastleFullTest() { /* removed */ }
    public static void Run() { /* removed */ }
    static void OnMode(PlayModeStateChange change) { /* removed */ }
    static void ResetProgressCache();
    static void RestoreProgress() { /* removed */ }
    static void Tick() { /* removed */ }
    static object Wait(string label,Func<bool> condition,float timeout) { /* removed */ }
    static void Require(bool ok,string label) { /* removed */ }
    static void Note(string text);
    static void Finish(bool ok) { /* removed */ }
    static CastleRoomGenerator Generator;
    static Vector3 RoomPoint(CastleRoomGenerator g,int room,Vector3 offset);
    static void Go(Vector3 point);
    static void SurfaceGo(Vector3 point) { /* removed */ }
    static void KillInRoom(CastleRoomEncounter e) { /* removed */ }
    static void SetHp(Player p,float hp);
    static IEnumerator Script() { /* removed */ }
}
