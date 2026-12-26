// Intentionally broken: the implementation was removed.
namespace Assets.Scripts.AMagic
{
    public class MagicWeapon : MonoBehaviour
    {
        private List<Element> elements;
        public List<Shape> shapes;
        public List<Shape> shapes2;
        private LineRenderer lineRenderer;
        private GameObject landingIndicator;
        private Material aimingMaterial;
        private Material activeAimingMaterial;
        private struct CameraSpeedState
        {
            public CinemachineFreeLook camera;
            public float originalXSpeed;
            public float originalYSpeed;
        }
        private List<CameraSpeedState> activeCameraSpeeds;
        private PlayerController playerController;
        private float castTime;
        private float castOffset;
        private float aimRayDistance;
        private bool isCasting;
        public bool IsCasting;
        private const float BaseCastSpeed;
        public float CastSpeed { /* removed */ }
        public static float LastCastMs { /* removed */ }
        public event System.Action OnCast;
        public event System.Action<System.Collections.Generic.IReadOnlyList<Shape>> OnSpellPrepared;
        public PlayerController Owner;
        public void SetPlayerController(PlayerController controller) { /* removed */ }
        private void Awake() { /* removed */ }
        private void OnDisable() { /* removed */ }
        public void AddSpell(Element element) { /* removed */ }
        public void RemoveSpell(Element element) { /* removed */ }
        public static bool CastingBlocked;
        public void Update() { /* removed */ }
        public void StartCast() { /* removed */ }
        private Texture2D CreateDashedTexture() { /* removed */ }
        private void SetupTransparentMaterial(Material mat, bool isAdditive) { /* removed */ }
        private void InitializeAimingAssets() { /* removed */ }
        private void DisableAimingAssets() { /* removed */ }
        private Vector3 GetMouseTargetPoint() { /* removed */ }
        private void SetMaterialColor(Material mat, Color col) { /* removed */ }
        private Color GetMaterialColor(Material mat) { /* removed */ }
        private void UpdateTrajectory(ProjectileForm projectileForm, Vector3 targetPos) { /* removed */ }
        private IEnumerator FadeOutAimingAssets(LineRenderer lr, GameObject indicator, Shape shape, float duration) { /* removed */ }
        private IEnumerator CastRoutine() { /* removed */ }
    }
    public class Element
    {
    }
}
