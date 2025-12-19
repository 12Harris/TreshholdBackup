using UnityEngine;
using UnityEditor;

public class SerializedDataViewer : EditorWindow
{
    private Object targetObject;
    private SerializedObject serializedObject;
    private Vector2 scrollPos;

    [MenuItem("Tools/Serialized Data Viewer")]
    public static void ShowWindow()
    {
        GetWindow<SerializedDataViewer>("Serialized Data Viewer");
    }

    void OnGUI()
    {
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Select Object to Inspect", EditorStyles.boldLabel);

        EditorGUI.BeginChangeCheck();
        targetObject = EditorGUILayout.ObjectField("Target Object", targetObject, typeof(Object), true);
        if (EditorGUI.EndChangeCheck())
        {
            if (targetObject != null)
                serializedObject = new SerializedObject(targetObject);
            else
                serializedObject = null;
        }

        EditorGUILayout.Space();

        if (serializedObject != null)
        {
            serializedObject.Update();

            scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

            SerializedProperty property = serializedObject.GetIterator();

            bool expanded = true;
            if (property.NextVisible(true))
            {
                do
                {
                    EditorGUILayout.PropertyField(property, true);
                } while (property.NextVisible(false));
            }

            EditorGUILayout.EndScrollView();

            serializedObject.ApplyModifiedProperties();
        }
        else
        {
            EditorGUILayout.HelpBox("Drag any Unity object (like a ScriptableObject, prefab, or GameObject) into the field above to inspect its serialized data.", MessageType.Info);
        }
    }
}