// Intentionally broken: the implementation was removed.
public enum CastleGift { /* removed */ }
public static class CastleRun
{
    public sealed class GiftInfo
    {
        public CastleGift id;
        public string title, description;
        public bool rare;
        public string family;
        public Color color;
    }
    static readonly Color LaserC;
    public static readonly GiftInfo[] Gifts { /* removed */ }
    static GiftInfo G(CastleGift id,string t,string d,bool rare,string family,Color c) { /* removed */ }
    public static GiftInfo Info(CastleGift id);
    static readonly List<CastleGift> owned;
    static readonly Dictionary<ShardType,int> pendingShards;
    public static IReadOnlyList<CastleGift> Owned;
    public static int Gold { /* removed */ }
    public static int Keys { /* removed */ }
    public static bool Cursed { /* removed */ }
    public static int PendingShardCount { /* removed */ }
    public static event Action Changed;
    public static GiftInfo[] Offer { /* removed */ }
    static Action offerDone;
    static int staffHits;
    static void ResetStatics() { /* removed */ }
    public static bool Has(CastleGift gift);
    public static void Log(string text);
    static readonly Color GoldC;
    public static HudIcon FamilyIcon(GiftInfo info) { /* removed */ }
    public static void AddGold(int amount) { /* removed */ }
    public static bool SpendGold(int amount) { /* removed */ }
    public static void AddKey() { /* removed */ }
    public static bool UseKey() { /* removed */ }
    public static void SetCursed() { /* removed */ }
    public static void AddMagicShards(int amount) { /* removed */ }
    public static void AddGift(CastleGift gift) { /* removed */ }
    public static void OfferGifts(bool rare,Action done { /* removed */ }
    public static void Choose(int index) { /* removed */ }
    public static void Grant(CastleRoomReward reward) { /* removed */ }
    public static void BankShards() { /* removed */ }
    public static void EndRun() { /* removed */ }
    public static void Clear() { /* removed */ }
    public static void DecayOne() { /* removed */ }
    public static float ModifySpellDamage(ShardType form,float damage) { /* removed */ }
    public static int ModifyEnchantHits(int hits);
    public static void OnSpellHit(ShardType form,IDamageable target,float damage,Vector3 point) { /* removed */ }
    public static void OnStaffHit(Transform owner) { /* removed */ }
}
