using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Text.RegularExpressions;

public class DateSlider : MonoBehaviour {
    public Slider dateSlider;
    public DatePanal datePanal;
    private float lastSliderValue;
    public float interpolationSpeed = 1000f;

    void Start() {
        dateSlider = GetComponent<Slider>();

        if(dateSlider == null) {
            Debug.LogError("Slider component not found on this GameObject.");
            return;
        }

        DateTime startDate = new DateTime(DateManager.Instance.CurrentDate.Year, 1, 1);
        DateTime endDate = new DateTime(DateManager.Instance.CurrentDate.Year, 12, 31);

        int totalDays = (endDate - startDate).Days;

        DateTime currentDate = DateTime.Now;
        int daysPassed = (currentDate - startDate).Days;
        float progress = (float)daysPassed / totalDays;

        lastSliderValue = progress;
        dateSlider.value = progress;
    }

    public void ValueChanged() {
        DateTime startDate = new DateTime(DateManager.Instance.CurrentDate.Year, 1, 1);
        DateTime endDate = new DateTime(DateManager.Instance.CurrentDate.Year, 12, 31);

        float t = Mathf.Clamp01(Time.deltaTime * interpolationSpeed);

        float interpolatedValue = dateSlider.value; //Mathf.Lerp(lastSliderValue, dateSlider.value, t);


        float floatValue = interpolatedValue;
        lastSliderValue = floatValue;
        dateSlider.value = floatValue;

        int daysInYear = DateTime.IsLeapYear(DateManager.Instance.CurrentDate.Year) ? 366 : 365;
        int daysElapsed = Mathf.Clamp(Mathf.FloorToInt(floatValue * daysInYear), 0, daysInYear - 1);
        DateTime interpolatedDate = new DateTime(DateManager.Instance.CurrentDate.Year, 1, 1).AddDays(daysElapsed);


        DateManager.Instance.CurrentDate = interpolatedDate;
        DateManager.selectedDay = daysElapsed;
        CameraController.canTurn = false;
    }
    public void ChangeYear(int _yearsToAdd) {
        DateManager.Instance.CurrentDate = DateManager.Instance.CurrentDate.AddYears(_yearsToAdd);
        datePanal.UpdateText();
    }
}
