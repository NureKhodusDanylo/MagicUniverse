// Intentionally broken: the implementation was removed.
namespace Assets.Scripts.Enemy.BiomeFormations
{
    public sealed class EnemyCirclingRunner : MonoBehaviour
    {
        public Transform target;
        public float orbitRadius;
        public float orbitSpeed;
        public bool clockwise;
        private EnemyFormationAgent agent;
        private EnemyStateManager stateManager;
        private EnemyFormationSettings circlingPreset;
        private float currentAngle;
        private bool initialized;
        public void Setup(Transform playerTarget, float radius, float speed, bool isClockwise, EnemyTacticsSettings tactics) { /* removed */ }
        private void OnDestroy() { /* removed */ }
    }
}
