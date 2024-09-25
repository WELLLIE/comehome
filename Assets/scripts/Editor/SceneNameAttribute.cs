using UnityEditor;
using UnityEngine;
public class SceneNameAttribute : PropertyAttribute { }
[CustomPropertyDrawer(typeof(SceneNameAttribute))]
public class SceneNamePropertyDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (property.propertyType == SerializedPropertyType.String)
        {
            string[] sceneNames = GetSceneNames();
            int currentIndex = System.Array.IndexOf(sceneNames, property.stringValue);
            int newIndex = EditorGUI.Popup(position, label.text, currentIndex, sceneNames);
            if (newIndex >= 0)
            {
                property.stringValue = sceneNames[newIndex];
            }
        }
        else
        {
            EditorGUI.LabelField(position, label.text, "Use SceneName with string.");
        }
    }

    private string[] GetSceneNames()
    {
        string[] scenePaths = AssetDatabase.FindAssets("t:Scene");
        string[] sceneNames = new string[scenePaths.Length];

        for (int i = 0; i < scenePaths.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(scenePaths[i]);
            sceneNames[i] = System.IO.Path.GetFileNameWithoutExtension(path);
        }

        return sceneNames;
    }
}