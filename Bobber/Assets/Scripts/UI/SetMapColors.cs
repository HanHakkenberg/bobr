using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SetMapColors : MonoBehaviour {
    public RectTransform[] colorDisplays;
    private Image[] colorDisplayImages;
    private TextMeshProUGUI[] colorDisplayTexts;
    public RectTransform topUI;

    void Start() {
        DisableColorHolders();

        colorDisplayImages = new Image[colorDisplays.Length];
        colorDisplayTexts = new TextMeshProUGUI[colorDisplays.Length];

        for(int i = 0; i < colorDisplays.Length; i++) {
            colorDisplayImages[i] = colorDisplays[i].GetComponent<Image>();
            colorDisplayTexts[i] = colorDisplays[i].GetComponentInChildren<TextMeshProUGUI>();
        }

        DateManager.Instance.mapChanged += SetColorHolders;
        SetColorHolders();

    }

    public void DisableColorHolders() {
        for(int i = 0; i < colorDisplays.Length; i++) {
            colorDisplays[i].gameObject.SetActive(false);
        }
    }

    public void SetColorHolders() {
        DisableColorHolders();
        GradientColorKey[] colorToSet = DateManager.Instance._currentData.gradient.colorKeys;
        string[] nameToSet = DateManager.Instance._currentData.GetColorName();

        for(int i = 0; i < nameToSet.Length; i++) {
            colorDisplayTexts[i].text = nameToSet[i];
            colorDisplayImages[i].color = colorToSet[i].color;
            colorDisplays[i].gameObject.SetActive(true);
        }
        if(topUI != null) {
            LayoutRebuilder.ForceRebuildLayoutImmediate(topUI);
        }
    }
}
