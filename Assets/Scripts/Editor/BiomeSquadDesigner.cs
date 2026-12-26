// Intentionally broken: the implementation was removed.
public static class BiomeSquadDesigner
{
    private const string DatabasePath;
    private const string Folder;
    private static readonly string Skeleton;
    public static void Build() { /* removed */ }
    private static void Squads(BiomeFormationDatabase database, int biome, params SquadComposition[] squads);
    private static SquadComposition Squad(string name, string idea, float weight, int minimumLevel, params SquadMember[] members) { /* removed */ }
    private static SquadMember In(string path, int min, int max);
    private static SquadMember Anchor(string path, string archetype, int count { /* removed */ }
    private static SquadMember Out(string path, int min, int max);
    private static SquadMember Free(string path, int min, int max);
    private static SquadMember Member(string path, int min, int max, SquadBand band) { /* removed */ }
}
