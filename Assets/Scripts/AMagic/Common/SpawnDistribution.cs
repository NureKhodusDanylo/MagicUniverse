// Intentionally broken: the implementation was removed.
namespace Assets.Scripts.AMagic
{
    public struct SpawnPoint
    {
        public Vector3 Position;
        public Quaternion Rotation;
        public SpawnPoint(Vector3 position, Quaternion rotation) { /* removed */ }
    }
    public static class SpawnDistribution
    {
        public static List<SpawnPoint> FibonacciSphere( Vector3 center, int count, float radius, bool useRandomRotation { /* removed */ }
        public static List<SpawnPoint> Fan( Vector3 center, Quaternion baseRotation, int count, float startAngle, float endAngle, float distance, Vector3 rotationAxis, bool alternateOrder { /* removed */ }
        public static List<SpawnPoint> Linear( Vector3 origin, Quaternion rotation, int count, float interval) { /* removed */ }
        public static int CalcCount(float multiplier, float scaleFactor, int minCount) { /* removed */ }
    }
}
