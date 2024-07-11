using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TextEditor : BaseEditor {
    public TextMeshProUGUI textProTextGUI;
    public string replaceText;
    public List<string> replaceList = new List<string>();



    void Awake() {
        textProTextGUI = GetComponent<TextMeshProUGUI>();

        if(textProTextGUI == null) {
            Debug.LogError("I'm Empty!");
        }
    }

    public override void Initialize() {
        base.Initialize();
    }

    public override void CountryChanged() {
        base.CountryChanged();
        if(myCountryInfoData.data[myCountryIndex] != "") {
            textProTextGUI.text = myCountryInfoData.data[myCountryIndex];
        } else {
            textProTextGUI.text = replaceText;
        }
        CheckIfEmpty();
        CheckText();


        LayoutRebuilder.ForceRebuildLayoutImmediate(textProTextGUI.rectTransform);

        hasChanged.Invoke();
    }

    public override void RegionChanged() {
        base.RegionChanged();
        if(myCountryInfoData.data[myRegionIndex] != "") {
            textProTextGUI.text = myCountryInfoData.data[myRegionIndex];
        } else if(myCountryInfoData.data[myCountryIndex] != "" && useCountyIfEmpty) {
            textProTextGUI.text = myCountryInfoData.data[myCountryIndex];
        } else {
            textProTextGUI.text = replaceText;
        }
        CheckIfEmpty();
        CheckText();

        hasChanged.Invoke();
        LayoutRebuilder.ForceRebuildLayoutImmediate(textProTextGUI.rectTransform);
    }

    public void SetText(string toSet) {
        textProTextGUI.text = toSet;

        LayoutRebuilder.ForceRebuildLayoutImmediate(textProTextGUI.rectTransform);
    }

    public override void CheckIfEmpty() {
        if(textProTextGUI.text == replaceText) {
            Debug.Log("Empty" + gameObject.name);
            isEmpty.Invoke();
        } else {
            Debug.Log("Not Empty" + gameObject.name);
            isNotEmpty.Invoke();
        }
    }

    public void CheckText() {
        for(int i = 0; i < replaceList.Count; i++) {
            textProTextGUI.text = textProTextGUI.text.Replace(replaceList[i], "<sprite index=" + i + ">");
        }
    }
}