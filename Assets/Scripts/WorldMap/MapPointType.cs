// Intentionally broken: the implementation was removed.
public enum MapLayer { /* removed */ }
public enum MapPointIcon { /* removed */ }
public sealed class MapPointType : ScriptableObject
{
    public string categoryId;
    public string displayName;
    public MapPointIcon icon;
    public Color color;
    public Sprite customSprite;
    public float discoverRadius;
    public bool alwaysVisible;
}
