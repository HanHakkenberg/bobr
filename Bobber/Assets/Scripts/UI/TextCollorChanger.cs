using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TextCollorChanger : MonoBehaviour {
    public ContinentColor[] continents;
    TextMeshProUGUI toChange;


    void Start () {
        toChange = GetComponent<TextMeshProUGUI>();

        if(toChange == null) {
            Debug.LogError("No Textmesh");
        }
    }

    public void ChangeCollor() {

        for(int i = 0; i < continents.Length; i++) {
            if(continents[i].continentName == toChange.text) {
                toChange.color = continents[i].color;
                break;
            }
        }
    }
}

[System.Serializable]
public class ContinentColor {
    public string continentName;
    public Color color;
}
