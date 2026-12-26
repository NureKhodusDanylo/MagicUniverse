// Intentionally broken: the implementation was removed.
namespace Assets.Scripts.AMagic
{
    public class MagicShard : MonoBehaviour
    {
        private enum ShardState { /* removed */ }
        private ShardType shardType;
        private ShardState state;
        private float hoverAmplitude;
        private float hoverFrequency;
        private float rotateSpeed;
        private float magnetRadius;
        private float initialFlySpeed;
        private float flyAcceleration;
        private MeshFilter meshFilter;
        private MeshRenderer meshRenderer;
        private Material shardMaterial;
        private Vector3 velocity;
        private float groundLevel;
        private Vector3 hoverCenter;
        private float hoverOffset;
        private Transform visual;
        private ParticleSystem motes;
        private Color elementColor;
        private float nextMote;
        private GameObject playerTarget;
        private float currentFlySpeed;
        private bool isCollected;
        public void Initialize(ShardType type, Vector3 startPos, float shardScale { /* removed */ }
        private void Update() { /* removed */ }
        private void SimulateSpawningPhysics() { /* removed */ }
        private void EmitMote() { /* removed */ }
        private void AnimateHovering() { /* removed */ }
        private void CheckMagnetDistance() { /* removed */ }
        private void FlyToPlayerTarget() { /* removed */ }
        private void CollectShard() { /* removed */ }
        private IEnumerator ShrinkAndDestroyRoutine() { /* removed */ }
        private void OnDestroy() { /* removed */ }
    }
}
