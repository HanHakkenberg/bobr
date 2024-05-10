using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Text.RegularExpressions;

public class DateSlider : MonoBehaviour {
    public Slider dateSlider;
    private float lastSliderValue;
    public float interpolationSpeed = 1f;

    private DateManager myDateManager;

    void Start() {
        myDateManager = DateManager.Instance;

        dateSlider = GetComponent<Slider>();
        myDateManager.nonYearChange += SliderChanged;

        DateTime startDate = new DateTime(myDateManager.CurrentDate.Year, 1, 1);
        DateTime endDate = new DateTime(myDateManager.CurrentDate.Year, 12, 31);

        int totalDays = (endDate - startDate).Days;

        DateTime currentDate = DateTime.Now;
        int daysPassed = (currentDate - startDate).Days;
        float progress = (float)daysPassed / totalDays;

        lastSliderValue = progress;
        dateSlider.value = progress;
    }

    public void ValueChanged() {
        DateTime startDate = new DateTime(myDateManager.CurrentDate.Year, 1, 1);
        DateTime endDate = new DateTime(myDateManager.CurrentDate.Year, 12, 31);

        float t = Mathf.Clamp01(Time.deltaTime * interpolationSpeed);

        float interpolatedValue = dateSlider.value; //Mathf.Lerp(lastSliderValue, dateSlider.value, t);


        float floatValue = interpolatedValue;
        lastSliderValue = floatValue;
        dateSlider.value = floatValue;

        int daysInYear = DateTime.IsLeapYear(myDateManager.CurrentDate.Year) ? 366 : 365;
        int daysElapsed = Mathf.Clamp(Mathf.FloorToInt(floatValue * daysInYear), 0, daysInYear - 1);
        DateTime interpolatedDate = new DateTime(myDateManager.CurrentDate.Year, 1, 1).AddDays(daysElapsed);


        myDateManager.dateSliderValue = dateSlider.value;
        myDateManager.CurrentDate = interpolatedDate;

        DateManager.selectedDay = daysElapsed;
        CameraController.canTurn = false;
    }

    public void SliderChanged() {
        dateSlider.value = myDateManager.dateSliderValue;
    }
}
