using System;
using UnityEngine;

public class EventGraphEditor : GraphEditor {
    public int splitAmount = 3;

    public void FillEventAndHolidayData(string[] _dataSplit) {
        ClearMapGraph();

        if(_dataSplit.Length <= 1) {
            return;
        }
        int currentYear = DateManager.Instance.CurrentDate.Year;
        DateTime startDate = new DateTime(currentYear, 1, 1);

        DateTime currentDate;
        int daysPassed;
        Keyframe key;
        Keyframe firstKey = new Keyframe();
        float randomL;
        string[] dateParts = null;
        string _currentYearString = DateManager.Instance.CurrentDate.Year.ToString();


        for(int i = 0; i < _dataSplit.Length - 1; i += splitAmount) {

            if(i > _dataSplit.Length) {
                break;
            }
            randomL = UnityEngine.Random.Range(0f, 1.0f);

            dateParts = _dataSplit[i + 2].Split('~');
            dateParts[0] = _currentYearString + "-" + dateParts[0];

            if(dateParts.Length > 1) {
                dateParts[1] = _currentYearString + "-" + dateParts[1];
            }


            for(int c = 0; c < dateParts.Length; c++) {
                currentDate = DateTime.Parse(dateParts[c]);
                daysPassed = (currentDate - startDate).Days;
                key = new Keyframe(daysPassed, randomL);

                if(c == 1) {
                    CreateGraph(key, firstKey, true);
                } else {
                    firstKey = key;
                    CreateGraph(key, firstKey, false);
                }
            }
        }
    }
}
