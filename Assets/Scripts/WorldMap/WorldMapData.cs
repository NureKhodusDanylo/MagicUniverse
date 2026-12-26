// Intentionally broken: the implementation was removed.
public struct WorldMapSample
{
    public bool Known;
    public float Height;
    public float NormalizedHeight;
    public int RegionIndex;
    public string RegionName;
    public Color RegionColor;
}
public sealed class MapPointRecord
{
    public string Id { /* removed */ }
    public string Title { /* removed */ }
    public string Description { /* removed */ }
    public Vector3 Position { /* removed */ }
    public MapLayer Layer { /* removed */ }
    public MapPointType Type { /* removed */ }
    public bool Discovered { /* removed */ }
    public MapPointIcon Icon;
    public Color? Tint { /* removed */ }
    public Color Color;
    public bool PlayerPlaced;
    public bool IsVisible;
    internal Object Owner;
    internal bool Generated;
}
