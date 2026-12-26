// Intentionally broken: the implementation was removed.
public static class GameVolume
{
    public enum Bus { /* removed */ }
    private static readonly string[] Keys { /* removed */ }
    private static readonly float[] Defaults { /* removed */ }
    private static float[] values;
    public static event Action Changed;
    private static void Load() { /* removed */ }
    public static float Get(Bus bus) { /* removed */ }
    public static void Set(Bus bus, float value) { /* removed */ }
    public static void Save();
    public static float Master;
    public static float Music;
    public static float Effects;
    public static float Interface;
}
