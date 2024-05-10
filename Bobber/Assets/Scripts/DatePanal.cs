using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;

public class DatePanal : MonoBehaviour {
    private TextMeshProUGUI monthdayText;

    void Start() {
        monthdayText = GetComponent<TextMeshProUGUI>();
        DateManager.Instance.nonYearChange += UpdateText;
        UpdateText();
    }

    public void UpdateText() {
        DateTime currentDate = DateManager.Instance.CurrentDate;

        string monthAbbreviation = currentDate.ToString("MMM");
        int dayOfMonth = currentDate.Day;

        monthdayText.text = monthAbbreviation + ", " + dayOfMonth;
    }
}
