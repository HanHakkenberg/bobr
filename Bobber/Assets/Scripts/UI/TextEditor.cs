using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class TextEditor : BaseEditor {
    private TextMeshProUGUI textProTextGUI;
    public string replaceText;

    public override void Initialize() {
        textProTextGUI = GetComponent<TextMeshProUGUI>();

        if(textProTextGUI == null) {
            Debug.LogError("I'm Empty!");
        }


        base.Initialize();
    }

    public override void CountryChanged() {
        base.CountryChanged();
        textProTextGUI.text = myCountryInfoData.data[myCountryIndex];

        LayoutRebuilder.ForceRebuildLayoutImmediate(textProTextGUI.rectTransform);


        hasChanged.Invoke();
    }

    public override void RegionChanged() {
        base.RegionChanged();
        if(myCountryInfoData.data[myRegionIndex] != "") {
            textProTextGUI.text = myCountryInfoData.data[myRegionIndex];
        } else if(myCountryInfoData.data[myCountryIndex] != "" && useCountyIfEmpty) {
            textProTextGUI.text = myCountryInfoData.data[myCountryIndex];
        } else{
            textProTextGUI.text = replaceText;
        }

        hasChanged.Invoke();
        LayoutRebuilder.ForceRebuildLayoutImmediate(textProTextGUI.rectTransform);
    }

    public void SetText(string toSet) {
        textProTextGUI.text = toSet;

        LayoutRebuilder.ForceRebuildLayoutImmediate(textProTextGUI.rectTransform);
    }
}
