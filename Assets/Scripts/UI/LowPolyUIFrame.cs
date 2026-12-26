// Intentionally broken: the implementation was removed.
public class LowPolyUIFrame : Graphic
{
    public enum JitterType { /* removed */ }
    public enum ColorMode { /* removed */ }
    public enum ShadingType { /* removed */ }
    public Texture panelTexture;
    public int resolutionX;
    public int resolutionY;
    public bool fillCenter;
    public float borderThickness;
    public int seed;
    public float outerJitter;
    public float innerJitter;
    public float zJitter;
    public JitterType jitterType;
    public float noiseScale;
    public bool animate;
    public float animationSpeed;
    public float animationFrequency;
    public float animationAmplitude;
    public ColorMode colorMode;
    public Color primaryColor;
    public Color secondaryColor;
    public float gradientAngle;
    public ShadingType shadingType;
    public float shadingIntensity;
    public Vector3 fakeLightDirection;
    public bool useCelShading;
    public int celShadingLevels;
    public bool overrideBorderColor;
    public Color borderColor;
    public bool addOutline;
    public Color outlineColor;
    public float outlineWidth;
    public override Texture mainTexture;
    private float timeOffset;
    protected override void OnPopulateMesh(VertexHelper vh) { /* removed */ }
    private Vector3 CalculateGridDisplacement(int c, int r, int segX, int segY, float time, Rect rect, float borderThickness) { /* removed */ }
    private Color GetFaceColor(Vector3 a, Vector3 b, Vector3 c, int triIdx, bool isOuterBand, Rect rect) { /* removed */ }
    private void AddTriangleToMesh(VertexHelper vh, Vector3 a, Vector3 b, Vector3 c, Color color) { /* removed */ }
    private Vector2 GetUV(Vector3 pos, Rect rect) { /* removed */ }
    private float Hash(float x, float y, float z) { /* removed */ }
    private void Update() { /* removed */ }
    protected override void OnValidate() { /* removed */ }
}
