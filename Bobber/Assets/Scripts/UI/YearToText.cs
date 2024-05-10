using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class YearToText : MonoBehaviour
{
    private TextMeshProUGUI yearText;

    void Start()
    {
        yearText = GetComponent<TextMeshProUGUI>();
        UpdateText();

        DateManager.Instance.yearChanged += UpdateText;
    }

    public void UpdateText() {
        DateTime currentDate = DateManager.Instance.CurrentDate;

        yearText.text = currentDate.Year.ToString();
    }
}
