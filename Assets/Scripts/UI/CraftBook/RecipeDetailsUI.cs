// Intentionally broken: the implementation was removed.
public class RecipeDetailsUI : MonoBehaviour
{
    private GameObject popupRoot;
    private Button btn_Backdrop;
    private Button btn_Close;
    private TextMeshProUGUI recipeTitleText;
    private TextMeshProUGUI levelText;
    private Image lockIcon;
    private Color levelMetColor;
    private Color levelNotMetColor;
    private Transform ingredientsContainer;
    private GameObject ingredientSlotPrefab;
    private GameObject plusSeparatorPrefab;
    private TextMeshProUGUI emptyIngredientsText;
    private Transform inventoryRoot;
    private float slotOffsetX;
    private float slotOffsetY;
    private Image arrowImage;
    private Image resultIcon;
    private TextMeshProUGUI resultNameText;
    private TextMeshProUGUI resultCountText;
    private Button btn_Craft;
    private TextMeshProUGUI craftButtonText;
    private readonly List<GameObject> spawnedIngredientElements;
    private readonly List<CraftItem> displayedIngredients;
    private readonly List<TextMeshProUGUI> ingredientCountLabels;
    private CraftBookEntry currentRecipe;
    private int currentPlayerLevel;
    private bool initialized;
    private bool canCraft;
    private float nextRefreshTime;
    private CraftingService craftingService;
    private string lastCraftMessage;
    private float craftMessageUntil;
    public Action<CraftBookEntry> OnCraftRequested;
    public Action OnClosed;
    public bool IsOpen;
    private void Awake();
    private void OnEnable() { /* removed */ }
    private void EnsureInitialized() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    private void Update() { /* removed */ }
    public void ShowRecipe(CraftBookEntry recipe, int playerLevel { /* removed */ }
    public void RefreshDetails() { /* removed */ }
    public void Hide() { /* removed */ }
    private void ClearIngredients() { /* removed */ }
    private void PopulateIngredients(List<CraftItem> ingredients) { /* removed */ }
    private void CreateIngredientSlot(CraftItem ingredient, Vector2 position) { /* removed */ }
    private void EnsureIngredientScroll() { /* removed */ }
    private const float ScrollbarWidth;
    private static void Position(GameObject element, Vector2 position) { /* removed */ }
    private void RefreshCountsAndCraftState() { /* removed */ }
    private int GetLegacyOwnedCount(string itemId) { /* removed */ }
    private void HandleCraftClick() { /* removed */ }
}
