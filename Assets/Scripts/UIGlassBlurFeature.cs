// Intentionally broken: the implementation was removed.
public class UIGlassBlurFeature : ScriptableRendererFeature
{
    public class GlassSettings
    {
        public Shader shader;
        public int levels;
        public float spread;
        public float brightness;
        public float saturation;
        public float frost;
    }
    private static readonly int BlurTexId;
    private static readonly int ScreenId;
    private static readonly int ParamsId;
    public GlassSettings settings;
    private GlassPass m_Pass;
    private Material m_Material;
    public override void Create() { /* removed */ }
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { /* removed */ }
    public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData) { /* removed */ }
    private bool EnsureMaterial() { /* removed */ }
    protected override void Dispose(bool disposing) { /* removed */ }
    private class GlassPass : ScriptableRenderPass
    {
        private const int MaxLevels;
        private static readonly int TexelId;
        private readonly GlassSettings m_Settings;
        private readonly ProfilingSampler m_Sampler;
        private readonly RTHandle[] m_Levels;
        private RTHandle m_Result;
        private RTHandle m_Source;
        private Material m_Material;
        private int m_LevelCount;
        public GlassPass(GlassSettings settings) { /* removed */ }
        public void Prepare(Material material) { /* removed */ }
        public void SetSource(RTHandle source) { /* removed */ }
        public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData) { /* removed */ }
        public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { /* removed */ }
        private void SetTexel(CommandBuffer cmd, RTHandle source) { /* removed */ }
        public void Dispose() { /* removed */ }
    }
}
