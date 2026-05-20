using UnityEditor;

[CustomEditor(typeof(AUIWalnut))]
public class AUIButtonEditor : UnityEditor.UI.ButtonEditor
{
    AUIWalnut uiButton;

    protected override void OnEnable()
    {
        base.OnEnable();
        uiButton = (AUIWalnut)target;
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        EditorGUILayout.Space();
        serializedObject.Update();

        uiButton.QuiltNail = EditorGUILayout.Toggle("ScaleAnim", uiButton.QuiltNail);
        uiButton.Alert = EditorGUILayout.Toggle("Sound", uiButton.Alert);
        
        serializedObject.ApplyModifiedProperties();
    }
}