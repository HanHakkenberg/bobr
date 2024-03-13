using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SetMapColors : MonoBehaviour
{
    public GameObject[] colorDisplays;
    private Image[] colorDisplayImages;
    private TextMeshProUGUI[] colorDisplayTexts;
    private RectTransform myRect;

    void Start()
    {
        DisableColorHolders();

        colorDisplayImages = new Image[colorDisplays.Length];
        colorDisplayTexts = new TextMeshProUGUI[colorDisplays.Length];

        for (int i = 0; i < colorDisplays.Length; i++) {
            colorDisplayImages[i] = colorDisplays[i].GetComponentInChildren<Image>();
            colorDisplayTexts[i] = colorDisplays[i].GetComponentInChildren<TextMeshProUGUI>();
        }

        DateManager.Instance.mapChanged += SetColorHolders;
        myRect = gameObject.GetComponent<RectTransform>();
        SetColorHolders();

    }

    public void DisableColorHolders(){ 
        for (int i = 0;i < colorDisplays.Length; i++) {
            colorDisplays[i].SetActive(false);
        }
    }

    public void SetColorHolders() {
        DisableColorHolders();
        GradientColorKey[] colorToSet = DateManager.Instance._currentData.gradient.colorKeys;
        string[] nameToSet = DateManager.Instance._currentData.colorNames;

        for(int i = 0; i < colorToSet.Length; i++) {
            colorDisplays[i].SetActive(true);
            colorDisplayImages[i].color = colorToSet[i].color;
            colorDisplayTexts[i].text = nameToSet[i];
        }
        LayoutRebuilder.ForceRebuildLayoutImmediate(myRect);
    }
}
