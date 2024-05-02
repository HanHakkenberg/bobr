using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class TextEditor : BaseEditor {
    public TextMeshProUGUI textProTextGUI;
    public string replaceText;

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

        hasChanged.Invoke();
        LayoutRebuilder.ForceRebuildLayoutImmediate(textProTextGUI.rectTransform);
    }

    public void SetText(string toSet) {
        textProTextGUI.text = toSet;

        LayoutRebuilder.ForceRebuildLayoutImmediate(textProTextGUI.rectTransform);
    }

    public override void CheckIfEmpty() {
            if(textProTextGUI.text == replaceText) {
                isEmpty.Invoke();
            } else {
                isNotEmpty.Invoke();
            }
    }
}
