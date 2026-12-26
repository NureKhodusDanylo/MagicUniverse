// Intentionally broken: the implementation was removed.
public static class CastleInteriorVerification
{
    static double started, stepTime;
    static int step, seed;
    static Vector3 origin;
    static Color expectedTheme;
    static GameObject player;
    static string report, cameraConfiguration, firstLayout;
    static CastleInteriorVerification() { /* removed */ }
    static string CameraConfiguration();
    public static void ValidateLayouts() { /* removed */ }
    public static void Run() { /* removed */ }
    static void OnMode(PlayModeStateChange change) { /* removed */ }
    static void Tick() { /* removed */ }
    static float IgnoreDamage(float damage);
    static void CheckCamera(CastleRoomGenerator generator,int index) { /* removed */ }
    static void Require(bool condition,string label) { /* removed */ }
    static void Finish(bool ok) { /* removed */ }
    public static void Capture(Camera camera,string file) { /* removed */ }
}
