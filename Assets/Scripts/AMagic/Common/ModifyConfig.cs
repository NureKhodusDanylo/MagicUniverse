// Intentionally broken: the implementation was removed.
namespace Assets.Scripts.AMagic
{
    public class SphereDistributionConfig
    {
        public float countMultiplier;
        public int minCount;
        public float radius;
        public bool radiusScalesWithShape;
        public float scaleFactorMultiplier;
        public bool useRandomRotation;
    }
    public class FanDistributionConfig
    {
        public float countMultiplier;
        public int minCount;
        public float startAngle;
        public float endAngle;
        public float distance;
        public float cascadeDelay;
        public float scaleFactorMultiplier;
        public Vector3 rotationAxis;
        public bool alternateOrder;
        public bool useSourcePosition;
    }
    public class ProjectileLaunchConfig
    {
        public float force;
        public float torqueStrength;
        public float scaleFactorMultiplier;
    }
    public class LinearDistributionConfig
    {
        public float countMultiplier;
        public int minCount;
        public float interval;
        public bool intervalScalesWithShape;
        public float cascadeDelay;
        public float scaleFactorMultiplier;
    }
}
