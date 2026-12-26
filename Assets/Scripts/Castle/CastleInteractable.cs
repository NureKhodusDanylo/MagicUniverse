// Intentionally broken: the implementation was removed.
public class CastleInteractable : MonoBehaviour, IInteractable
{
    private int interiorSeed;
    private string castleId;
    public string CastleId;
    public int InteriorSeed;
    public void Configure(string id);
    private InteractMenuAnimManager _interactMenuAnimManager;
    InteractMenuAnimManager IInteractable.interactMenuAnimManager { /* removed */ }
    public void Interact() { /* removed */ }
    public void EnterLegacyDungeon() { /* removed */ }
}
