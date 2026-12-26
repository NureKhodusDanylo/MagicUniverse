// Intentionally broken: the implementation was removed.
public class CastleInteriorTransition : MonoBehaviour
{
    public const string ScenePath;
    public static bool IsBusy { /* removed */ }
    public static bool IsInside { /* removed */ }
    private static CastleInteriorTransition instance;
    private Vector3 returnPosition;
    private Quaternion returnRotation;
    private GameObject player;
    private bool previousDungeon;
    private int castleSeed;
    private Color castleColor;
    private string castleId;
    private int castleBiome;
    private Vector3? forcedReturn;
    private bool victory;
    public static Color InteriorColor;
    public static string CurrentCastleId;
    public static int CurrentBiome;
    public static event System.Action<string,int> CastleDefeated;
    private static void ResetState() { /* removed */ }
    public static void Enter(int seed { /* removed */ }
    public static void ExitAfterVictory(int biome) { /* removed */ }
    public static void Teleport(Vector3 position, Quaternion rotation) { /* removed */ }
    public static void Exit() { /* removed */ }
    private IEnumerator Travel(bool entering) { /* removed */ }
    private void Warp(Vector3 position, Quaternion rotation) { /* removed */ }
    private void ClearInteraction() { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
