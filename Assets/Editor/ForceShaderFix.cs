using UnityEngine;
using UnityEditor;

public class ForceShaderFix : EditorWindow
{
    [MenuItem("Tools/Fix URP Materials")]
    static void FixURPMaterials()
    {
        string[] guids = AssetDatabase.FindAssets("t:Material");

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (mat == null) continue;

            // URP shader check (null or contains URP)
            if (mat.shader == null || mat.shader.name.Contains("Universal Render Pipeline"))
            {
                // For 2D games, use Sprites/Default
                mat.shader = Shader.Find("Sprites/Default");

                Debug.Log("Fixed material: " + path);
                EditorUtility.SetDirty(mat);
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("All URP materials updated.");
    }
}
