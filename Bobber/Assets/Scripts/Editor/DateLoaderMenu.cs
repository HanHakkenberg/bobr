using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System.Linq;

[System.Serializable]
public class GradientColorIndexDataPair {
    public string name;
    public string key; // New field for the key
    public ColorIndexData colorIndexData;
    public bool nameEditable;

    public GradientColorIndexDataPair(string name, string key, ColorIndexData colorIndexData) {
        this.name = name;
        this.key = key;
        this.nameEditable = false;
        this.colorIndexData = colorIndexData;
    }
}

public class DateLoaderMenu : EditorWindow {
    public List<GradientColorIndexDataPair> gradientColorIndexPairs = new List<GradientColorIndexDataPair>();
    private string newName = "New Pair Name";
    private string newKey = "New Key";

    [MenuItem("Window/Date Loader")]
    public static void ShowWindow() {
        GetWindow<DateLoaderMenu>("Date Loader");
    }

    void OnGUI() {
        for(int i = 0; i < gradientColorIndexPairs.Count; i++) {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.BeginHorizontal();

            if(gradientColorIndexPairs[i].nameEditable) {
                string originalName = gradientColorIndexPairs[i].name;
                gradientColorIndexPairs[i].name = EditorGUILayout.TextField(gradientColorIndexPairs[i].name);
                if(GUILayout.Button("✔", GUILayout.Width(20))) {
                    gradientColorIndexPairs[i].nameEditable = false;
                    // Rename associated ColorIndexData asset
                    RenameColorIndexDataAsset(originalName, gradientColorIndexPairs[i].name, gradientColorIndexPairs[i].colorIndexData);
                }
            } else {
                EditorGUILayout.LabelField(gradientColorIndexPairs[i].name);
                if(GUILayout.Button("✎", GUILayout.Width(20))) {
                    gradientColorIndexPairs[i].nameEditable = true;
                }
            }

            EditorGUILayout.EndHorizontal();

            // Now accessing gradient from ColorIndexData
            gradientColorIndexPairs[i].colorIndexData.gradient = EditorGUILayout.GradientField("Gradient", gradientColorIndexPairs[i].colorIndexData.gradient);
            gradientColorIndexPairs[i].colorIndexData = EditorGUILayout.ObjectField("Color Index Data", gradientColorIndexPairs[i].colorIndexData, typeof(ColorIndexData), false) as ColorIndexData;

            // Add field for the key
            gradientColorIndexPairs[i].key = EditorGUILayout.TextField("Key", gradientColorIndexPairs[i].key);

            if(GUILayout.Button("Load Data")) {
                // Implement logic to load data using the key
                LoadData(gradientColorIndexPairs[i]);
                EditorUtility.SetDirty(gradientColorIndexPairs[i].colorIndexData);
                AssetDatabase.SaveAssets();
            }

            if(GUILayout.Button("Remove Pair")) {
                RemoveGradientColorIndexPair(i);
                break;
            }

            EditorGUILayout.EndVertical();
        }

        if(GUILayout.Button("Add Pair")) {
            // Create ColorIndexData ScriptableObject
            ColorIndexData newData = ScriptableObject.CreateInstance<ColorIndexData>();
            newData.gradient = new Gradient(); // Initialize gradient
            AssetDatabase.CreateAsset(newData, "Assets/ColorData/Backup/NewColorIndexData.asset");
            AssetDatabase.SaveAssets();

            // Add pair with created ColorIndexData to the list
            gradientColorIndexPairs.Add(new GradientColorIndexDataPair(newName, newKey, newData));
        }

        newName = EditorGUILayout.TextField("New Pair Name", newName);
        newKey = EditorGUILayout.TextField("New Key", newKey);

        if(GUILayout.Button("Save Scriptable")) {
            SaveScriptableAssets();
        }

        if(GUILayout.Button("Click Me")) {
            Debug.Log(gradientColorIndexPairs[0].colorIndexData.ContainsKey("afghanistan"));
        }
    }

    // Function to load data using key
    private void LoadData(GradientColorIndexDataPair currentLoad) {
        // Implement your logic here to load data using the provided key
        if(currentLoad.key != null) {
            Loader myLoader = new Loader();
            myLoader.LoadInstantly(currentLoad.key, currentLoad.colorIndexData);
        }
    }

    // Function to rename ColorIndexData asset
    private void RenameColorIndexDataAsset(string oldName, string newName, ColorIndexData colorIndexData) {
        string assetPath = AssetDatabase.GetAssetPath(colorIndexData);
        string directory = Path.GetDirectoryName(assetPath);
        string newAssetPath = directory + "/" + newName + ".asset";

        AssetDatabase.RenameAsset(assetPath, newName);
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(newAssetPath);
    }

    // Function to remove GradientColorIndexPair
    private void RemoveGradientColorIndexPair(int index) {
        GradientColorIndexDataPair pair = gradientColorIndexPairs[index];

        // Delete associated ColorIndexData asset
        if(pair.colorIndexData != null) {
            string assetPath = AssetDatabase.GetAssetPath(pair.colorIndexData);
            AssetDatabase.DeleteAsset(assetPath);
        }

        // Remove pair from the list
        gradientColorIndexPairs.RemoveAt(index);
    }

    // Function to save ScriptableObjects
    private void SaveScriptableAssets() {
        foreach(var pair in gradientColorIndexPairs) {
            if(pair.colorIndexData != null) {
                EditorUtility.SetDirty(pair.colorIndexData);
            }
        }
        AssetDatabase.SaveAssets();
        Debug.Log("Scriptable assets saved.");
    }
}
