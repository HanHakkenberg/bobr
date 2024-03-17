using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;

public class DatePanal : MonoBehaviour {
    public TextMeshProUGUI yearText;
    public TextMeshProUGUI monthdayText;

    void Start() {
        DateManager.Instance.dateChanged += UpdateText;
        UpdateText();
    }

    public void UpdateText() {
        DateTime currentDate = DateManager.Instance.CurrentDate;

        yearText.text = currentDate.Year.ToString();

        string monthAbbreviation = currentDate.ToString("MMM");
        int dayOfMonth = currentDate.Day;

        monthdayText.text = monthAbbreviation + ", " + dayOfMonth;
    }
}
