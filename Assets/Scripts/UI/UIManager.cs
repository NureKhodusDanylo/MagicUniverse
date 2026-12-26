// Intentionally broken: the implementation was removed.
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { /* removed */ }
    private InventoryUIController inventoryUI;
    private BestiaryUIController bestiaryUI;
    private CraftBookUIController craftBookUI;
    private WorldMapUIController worldMapUI;
    private KeyCode inventoryKey;
    private KeyCode inventoryKeyAlt;
    private KeyCode bestiaryKey;
    private KeyCode craftBookKey;
    private KeyCode craftBookKeyAlt;
    private KeyCode mapKey;
    private KeyCode meleeForgeKey;
    private KeyCode devPolygonKey;
    private KeyCode dotLabKey;
    private KeyCode closeAllKey;
    private bool lockCursorDuringGameplay;
    private bool switchingWindows;
    private bool windowPaused;
    private float scaleBeforeWindow;
    public InventoryUIController InventoryController { /* removed */ }
    private bool ownsCursor;
    private CursorLockMode previousLock;
    private bool previousVisible;
    public bool IsAnyWindowOpen;
    private void Awake() { /* removed */ }
    private void OnEnable() { /* removed */ }
    private void Start() { /* removed */ }
    private void ResolveControllers() { /* removed */ }
    private void Update() { /* removed */ }
    private void LateUpdate() { /* removed */ }
    private bool PausingWindowOpen;
    private void UpdateWindowPause() { /* removed */ }
    public void BeforeWindowOpened(MonoBehaviour source) { /* removed */ }
    public void NotifyWindowStateChanged() { /* removed */ }
    private void RestoreCursor() { /* removed */ }
    public void ToggleInventory() { /* removed */ }
    public void ToggleBestiary() { /* removed */ }
    public void ToggleCraftBook() { /* removed */ }
    public void ToggleMap() { /* removed */ }
    public void CloseAll() { /* removed */ }
    private void OnDisable() { /* removed */ }
    private void OnDestroy() { /* removed */ }
}
