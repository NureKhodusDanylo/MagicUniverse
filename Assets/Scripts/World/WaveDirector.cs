// Intentionally broken: the implementation was removed.
public enum ThreatRole { /* removed */ }
public enum ThreatSlot { /* removed */ }
public static class WaveDirector
{
    public const int Rings;
    public const int LoopLength;
    public static readonly int[] SignatureRing { /* removed */ }
    public static int LoopOf(int ring);
    public static float Budget(int ring);
    public static int SignatureIndex(int ring) { /* removed */ }
    public struct Threat
    {
        public ThreatRole role;
        public float cost;
        public Threat(ThreatRole role, float cost) { /* removed */ }
    }
    private static readonly Dictionary<string, Threat> threats { /* removed */ }
    public static string Key(string prefab, string archetype);
    public static Threat ThreatOf(string prefab, string archetype) { /* removed */ }
    public static ThreatSlot SlotOf(ThreatRole role) { /* removed */ }
    public static SquadBand BandOf(ThreatRole role) { /* removed */ }
    public static int LeadOrder(ThreatRole role) { /* removed */ }
    public sealed class Entry
    {
        public string prefab, archetype;
        public int count;
        public Entry(string prefab, int count, string archetype { /* removed */ }
        public Threat Threat;
    }
    public sealed class Wave
    {
        public int ring;
        public string name, pattern, lesson;
        public List<List<Entry>> pulses;
        public CrowdFigure[] figures;
        public CrowdFigure FigureOf(int pulse);
        public float Cost { /* removed */ }
        public int Bodies { /* removed */ }
    }
    private static Wave W(int ring, string name, string pattern, string lesson, params Entry[][] pulses) { /* removed */ }
    private static Entry[] P(params Entry[] entries);
    private static Entry E(string prefab, int count, string archetype;
    private const string Ironclad;
    public static readonly Wave[] Signature { /* removed */ }
    public static int RingOf(int location, int safeLocations);
    public const float MinScale;
    public static Wave For(int ring);
    public static Wave For(int ring, int biome) { /* removed */ }
    private static Wave Crowds(Race race) { /* removed */ }
    public const float TrialBudget;
    public static Wave Trial(int ring);
    public static Wave Trial(int ring, int biome) { /* removed */ }
    private static Wave Build(int ring, float budget) { /* removed */ }
    private static bool Scalable(Entry entry) { /* removed */ }
    public sealed class Race
    {
        public string name, anchorBody, summoner;
        public Wave wave;
        public CrowdFigure[] firstFigures;
        public (Entry entry, int weight)[] trickle;
        internal Race Opens(params CrowdFigure[] figures) { /* removed */ }
    }
    private static (Entry, int) T(string prefab, int weight, string archetype;
    private static Race R(string name, string anchorBody, string summoner, Wave wave, params (Entry, int)[] trickle) { /* removed */ }
    public static readonly Race[] Races { /* removed */ }
    public static Race RaceOf(int biome);
    private static List<Entry> LoopAnchors(Race race, int ring) { /* removed */ }
    private static Wave BuildRace(Race race, int ring, float budget) { /* removed */ }
    private static bool Closes(Entry entry) { /* removed */ }
    private static bool Reaches(Entry entry) { /* removed */ }
    public static List<Entry> TrickleOf(Race race, int count, System.Random random, bool preferRanged { /* removed */ }
    public static int SquadSetFor(int ring);
}
