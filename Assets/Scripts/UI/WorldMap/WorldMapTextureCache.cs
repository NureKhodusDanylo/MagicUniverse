// Intentionally broken: the implementation was removed.
public sealed class WorldMapTextureCache
{
    public Texture2D Texture { /* removed */ }
    public Rect Bounds { /* removed */ }
    public int Revision { /* removed */ }
    public bool IsBuilding;
    readonly int resolution;
    readonly Color32[] pixels;
    readonly float[] heights;
    readonly int[] regions;
    readonly bool[] known;
    Rect pendingBounds;
    int pendingRevision;
    MapLayer pendingLayer;
    int row;
    public WorldMapTextureCache(int size) { /* removed */ }
    public void Request(WorldMapService service, MapLayer layer, Rect bounds) { /* removed */ }
    public bool Tick(WorldMapService service, int rows { /* removed */ }
    public void Invalidate() { /* removed */ }
    public void Dispose() { /* removed */ }
}
