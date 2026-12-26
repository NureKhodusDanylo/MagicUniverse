// Intentionally broken: the implementation was removed.
namespace MagicUniverse.World
{
    public static class MagicFx
    {
        public static readonly Color[] Palette { /* removed */ }
        private static Material glowMaterial;
        private static Material mistMaterial;
        private static Material leyMaterial;
        private static Material sigilMaterial;
        private static Texture2D mistTexture;
        public static float Night;
        public static Material GlowMaterial { /* removed */ }
        public static Material LeyMaterial { /* removed */ }
        public static Material SigilMaterial { /* removed */ }
        public static Material MistMaterial { /* removed */ }
        private static Texture2D MistTexture { /* removed */ }
        public static ParticleSystem CreateSystem(string name, Transform parent, Material material, int maxParticles) { /* removed */ }
        public static void SetFadeInOut(ParticleSystem ps, float fadeIn, float fadeOut) { /* removed */ }
    }
    public static class MagicSites
    {
        private static readonly float[] StarPoints { /* removed */ }
        public static GameObject Create(Vector3 position, Vector3 normal, System.Random rng) { /* removed */ }
        public static GameObject CreateSigilCluster(Vector3 position, System.Random rng) { /* removed */ }
        public static GameObject CreateLeyCircle(Vector3 position, Vector3 normal, System.Random rng) { /* removed */ }
        public static GameObject CreateWispGrove(Vector3 position, System.Random rng) { /* removed */ }
        private static Light AddLight(Transform parent, Color color, float range, float intensity, float height) { /* removed */ }
    }
}
