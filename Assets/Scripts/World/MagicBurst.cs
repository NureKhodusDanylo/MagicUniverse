// Intentionally broken: the implementation was removed.
namespace MagicUniverse.World
{
    public static class MagicBurst
    {
        private static Material ghostMaterial;
        private static Material beamMaterial;
        public static Material BeamMaterial { /* removed */ }
        public static Material GhostMaterial { /* removed */ }
        public static void Sparks(Vector3 position, Color color, int count, float speed, float size, float life, float upward { /* removed */ }
        public static void Shockwave(Vector3 position, Color color, int count, float speed, float size) { /* removed */ }
        public static void Lightning(Vector3 from, Vector3 to, Color color, float width, float life) { /* removed */ }
        public static void Pillar(Vector3 position, Color color, float height, float life) { /* removed */ }
        public static void RuneFlash(Vector3 position, Color color, float radius, float duration, float intensity { /* removed */ }
        public static void Dust(Vector3 position, Color color, int count, float radius, float size) { /* removed */ }
        public static void Flash(Vector3 position, Color color, float intensity, float range, float duration) { /* removed */ }
        public static void Afterimage(GameObject character, Color color, float duration) { /* removed */ }
        private static ParticleSystem OneShot(string name, Vector3 position, Material material, int maxParticles) { /* removed */ }
        private static void Emit(ParticleSystem ps, int count) { /* removed */ }
        private class DestroyAfter : MonoBehaviour
        {
            public float seconds;
            private void Start();
        }
        private class DestroyMeshOnDestroy : MonoBehaviour
        {
            public Mesh mesh;
            private void OnDestroy() { /* removed */ }
        }
        private class FadeLight : MonoBehaviour
        {
            public float duration;
            private Light lightSource;
            private float start, startIntensity;
            private void Start() { /* removed */ }
            private void Update() { /* removed */ }
        }
        private class FadeRune : MonoBehaviour
        {
            public Color color;
            public float duration;
            public float intensity;
            private float start;
            private MaterialPropertyBlock block;
            private MeshRenderer meshRenderer;
            private void Start() { /* removed */ }
            private void Update() { /* removed */ }
        }
        private class FadeGhost : MonoBehaviour
        {
            public Color color;
            public float duration;
            private float start;
            private MaterialPropertyBlock block;
            private Renderer[] renderers;
            private void Start() { /* removed */ }
            private void Update() { /* removed */ }
        }
    }
}
