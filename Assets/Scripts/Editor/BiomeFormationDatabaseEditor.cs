// Intentionally broken: the implementation was removed.
namespace Assets.Scripts.Editor
{
    public sealed class BiomeFormationDatabaseEditor : UnityEditor.Editor
    {
        private static int selectedBiomeTab;
        private static readonly string[] BiomeTabNames { /* removed */ }
        private SerializedProperty biomesProp;
        private void OnEnable() { /* removed */ }
        public override void OnInspectorGUI() { /* removed */ }
        private void DrawBiomeSet(SerializedProperty biomeSetProp, int biomeIndex) { /* removed */ }
        private void DrawFormationItem(SerializedProperty formProp, SerializedProperty parentList, int index) { /* removed */ }
        private void DrawShapeSpecificFields(SerializedProperty p, FormationShapeType shape) { /* removed */ }
    }
}
