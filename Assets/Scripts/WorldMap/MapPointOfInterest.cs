// Intentionally broken: the implementation was removed.
public sealed class MapPointOfInterest : MonoBehaviour
{
    public MapPointType type;
    public string pointId;
    public string title;
    public string description;
    public bool autoLayer;
    public MapLayer layer;
    public bool keepWhenDisabled;
    public bool keepAfterDestroy;
    public string RecordId;
    private void OnEnable();
    private void OnDisable() { /* removed */ }
    private void OnDestroy() { /* removed */ }
    public void Register() { /* removed */ }
    public void RefreshPosition();
    public void Forget() { /* removed */ }
}
