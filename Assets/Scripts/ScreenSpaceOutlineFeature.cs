// Intentionally broken: the implementation was removed.
public class ScreenSpaceOutlineFeature : ScriptableRendererFeature
{
    public class OutlineSettings
    {
        public RenderPassEvent renderPassEvent;
        public Material outlineMaterial;
        public float outlineScale;
        public Color outlineColor;
        public float depthThreshold;
        public float normalThreshold;
        public bool useDistanceFade;
        public float fadeStart;
        public float fadeEnd;
        public bool useLayerMask;
        public LayerMask outlineLayerMask;
        public bool debugShowMask;
        public bool pureSilhouette;
        public float detailDepth;
        public float minFoldPixels;
        public float minDetailPixels;
        public int supersample;
        public int maxSupersampledPixels;
    }
    public const uint DetailLayer;
    public const uint BareLayer;
    public const uint OuterLayer;
    public OutlineSettings settings;
    private OutlineMaskPass m_OutlineMaskPass;
    private OutlinePass m_OutlinePass;
    private Material m_MaskMaterial, m_DetailMaterial;
    class CameraBuffers
    {
        public RTHandle mask, maskDepth, normalsHi, depthHi, linesHi, layersHi;
        public float lastUsed;
        public void Release() { /* removed */ }
    }
    private readonly Dictionary<Camera, CameraBuffers> m_Buffers;
    private readonly List<Camera> m_Unused;
    private float m_LastSweep;
    private CameraBuffers BuffersFor(Camera camera) { /* removed */ }
    public override void Create() { /* removed */ }
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { /* removed */ }
    protected override void Dispose(bool disposing) { /* removed */ }
    class OutlineMaskPass : ScriptableRenderPass
    {
        private OutlineSettings settings;
        public CameraBuffers buffers;
        private Material m_MaskMaterial, m_DetailMaterial;
        private FilteringSettings m_FilteringSettings;
        internal static readonly ProfilingSampler MaskSampler;
        public OutlineMaskPass(OutlineSettings settings) { /* removed */ }
        public void SetMaskMaterial(Material mat, Material detail) { /* removed */ }
        public RTHandle GetMaskTexture() { /* removed */ }
        public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData) { /* removed */ }
        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { /* removed */ }
    }
    class OutlinePass : ScriptableRenderPass
    {
        internal static readonly ProfilingSampler DepthNormalsSampler;
        internal static readonly ProfilingSampler LinesSampler;
        internal static readonly ProfilingSampler CompositeSampler;
        static readonly List<ShaderTagId> k_DepthNormalsTags { /* removed */ }
        private OutlineSettings settings;
        private OutlineMaskPass m_OutlineMaskPass;
        public CameraBuffers buffers;
        private RTHandle m_ColorBuffer;
        private readonly RenderTargetIdentifier[] m_DepthNormalsTargets;
        private int m_Supersample;
        private Vector2Int m_ScreenSize;
        private FilteringSettings m_Opaque;
        public OutlinePass(OutlineSettings settings, OutlineMaskPass maskPass) { /* removed */ }
        public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData) { /* removed */ }
        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { /* removed */ }
    }
}
