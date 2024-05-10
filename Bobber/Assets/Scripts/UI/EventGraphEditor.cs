using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EventGraphEditor : GraphEditor {
    public int splitAmount = 3;


    public override void Initialize() {
        base.Initialize();
    }

    public override void CountryChanged() {
        base.CountryChanged();
        ClearMapGraph();
        int newIndex = DateManager.Instance.currentlySelectedCountryIndex;
        if(newIndex == -1) {
            return;
        }

        FillEventAndHolidayData();
        //SetMapGraph(DateManager.Instance._currentData.animationCurves[newIndex].keys);
        hasChanged.Invoke();
    }

    public override void RegionChanged() {
        base.RegionChanged();

        ClearMapGraph();
        int newIndex = DateManager.Instance.currentlySelectedRegionIndex;
        if(newIndex == -1) {
            newIndex = DateManager.Instance.currentlySelectedCountryIndex;
        }
        if(newIndex == -1) {
            return;
        }
        FillEventAndHolidayData();
        //SetMapGraph(DateManager.Instance._currentData.animationCurves[newIndex].keys);
        hasChanged.Invoke();
    }

    private void FillEventAndHolidayData() {
        ClearMapGraph();

        string[] _dataSplit;
        _dataSplit = myCountryInfoData.data[myCountryIndex].Split('|');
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
            if(_dataSplit[i + splitAmount - 1].Substring(0, 4) == "0000") {
                string modifiedSubstring = _currentYearString + _dataSplit[i + splitAmount - 1].Substring(4);

                _dataSplit[i + splitAmount - 1] = modifiedSubstring;
            } else if(_dataSplit[i + splitAmount - 1].Substring(0, 4) != _currentYearString) {
                return;
            }
            if(i > _dataSplit.Length) {
                break;
            }
            randomL = UnityEngine.Random.Range(0f, 1.0f);

            dateParts = _dataSplit[i + 2].Split('~');
            _dataSplit[i + 2] = dateParts[0].Substring(5);

            if(dateParts.Length > 1) {
                _dataSplit[i + 2] += " ~ " + dateParts[1].Substring(5);
            }
            if(dateParts[0].Contains("0000")) {
                dateParts[0] = currentYear.ToString() + dateParts[0].Substring(4);
            } else if(!dateParts[0].Contains(currentYear.ToString())) {
                break;
            }

            for(int c = 0; c < dateParts.Length; c++) {
                if(dateParts[c].Contains("0000")) {
                    dateParts[c] = currentYear.ToString() + dateParts[c].Substring(4);
                }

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
