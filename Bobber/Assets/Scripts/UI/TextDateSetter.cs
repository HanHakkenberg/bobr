using UnityEngine;
using TMPro;
using System;
using UnityEngine.UI;

public class TextDateSetter : MonoBehaviour {
    private TextMeshProUGUI dateText;
    private RectTransform rectTransform;
    public int dataIndex;

    void Start() {
        dateText = GetComponent<TextMeshProUGUI>();
        rectTransform = GetComponent<RectTransform>();
        DateManager.Instance.nonYearChange += SetText;
        SetText();
    }

    public void SetText() {
        dateText.text = DateManager.Instance.CurrentDate.ToString("dd MMMM");

        // Calculate the position based on DateManager.Instance.dateSliderValue
        float sliderValue = DateManager.Instance.dateSliderValue;
        float xPos = Mathf.Lerp(rectTransform.rect.width / 2f, -rectTransform.rect.width / 2f, sliderValue);
        // Set the new anchored position
        rectTransform.anchoredPosition = new Vector2(xPos, rectTransform.anchoredPosition.y);
        LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
    }
}