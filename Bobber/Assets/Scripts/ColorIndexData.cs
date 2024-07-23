using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ColorIndexData", menuName = "ScriptableObjects/ColorIndexData", order = 1)]
public class ColorIndexData : ScriptableObject {
    public string myKey;
    public string confirmationKey;

    public string mapName;
    public Gradient gradient;
    public List<AnimationCurve> animationCurves = new List<AnimationCurve>();
    public List<string> reasoning = new List<string>();
    public List<string> countryRegionName = new List<string>();
    public CollorInfo[] colorInfo;
    [TextArea] public string mapDisclaimer;

    public Color defaultColor = Color.blue;

    public Color GetColor(int _countryRegion, int _number) {
        float newNumber = (animationCurves[_countryRegion].Evaluate(_number));
        if(newNumber < 0) {
            return defaultColor;
        }
        return gradient.Evaluate(newNumber);
    }

    public int GetCountryRegionIndex(string _countryRegion) {
        return FindStringIndex(_countryRegion.ToLower());
    }

    public bool ContainsKey(string _toCheck) {
        if(FindStringIndex(_toCheck.ToLower()) == -1) {
            return false;
        } else {
            return true;
        }
    }

    int FindStringIndex(string searchString) {
        // Iterate through the list to find the index of the search string
        for(int i = 0; i < countryRegionName.Count; i++) {
            if(countryRegionName[i] == searchString) {
                // Return the index if the string is found
                return i;
            }
        }

        // Return -1 if the string is not found
        return -1;
    }

    public string[] GetColorName() {
        string[] _colorNames = new string[colorInfo.Length];

        for(int i = 0; i < colorInfo.Length; i++) {
            _colorNames[i] = colorInfo[i].collorName;
        }
        return _colorNames;
    }
}

[System.Serializable]
public class CollorInfo {
    public string collorName;
    public string collorInfo;
}