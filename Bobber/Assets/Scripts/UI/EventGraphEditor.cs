using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EventGraphEditor : GraphEditor
{
    [Header("Events Dates")]
    public TextMeshProUGUI yearDisplayText;
    public RectTransform dateGraphContainer;

    public GameObject[] eventDateDataDisplay;

    private TextMeshProUGUI[] eventDateNameDisplay;
    private TextMeshProUGUI[] eventDateDisplay;
    private TextMeshProUGUI[] eventLocationDisplay;

    private void Start() {
        eventDateNameDisplay = new TextMeshProUGUI[eventDateDataDisplay.Length];
        eventDateDisplay = new TextMeshProUGUI[eventDateDataDisplay.Length];
        eventLocationDisplay = new TextMeshProUGUI[eventDateDataDisplay.Length];

        for(int i = 0; i < eventDateDataDisplay.Length; i++) {
            Transform[] children = eventDateDataDisplay[i].GetComponentsInChildren<Transform>();

            eventDateNameDisplay[i] = children[1].GetComponent<TextMeshProUGUI>();
            eventLocationDisplay[i] = children[2].GetComponent<TextMeshProUGUI>();
            eventDateDisplay[i] = children[3].GetComponent<TextMeshProUGUI>();
        }

        yearDisplayText.text = DateManager.Instance.CurrentDate.Year.ToString();
    }

    private void ClearEventDateGraph() {
        foreach(Transform child in dateGraphContainer.transform) {
            Destroy(child.gameObject);
        }
        for(int i = 0; i < eventDateDataDisplay.Length; i++) {
            eventDateDataDisplay[i].SetActive(false);
        }
    }

    /*private void FillEventAndHolidayData() {
    string[] _dataSplit;

    _dataSplit = liveCountryInfoData.eventsAndHolidays[CheckString(liveCountryInfoData.eventsAndHolidays[regionInfoDataIndex])].Split('|');
    if(_dataSplit.Length <= 1) {
        return;
    }
    int currentYear = dateManager.CurrentDate.Year;
    DateTime startDate = new DateTime(currentYear, 1, 1);

    DateTime currentDate;
    int daysPassed;
    Keyframe key;
    Keyframe firstKey = new Keyframe();
    float randomL;
    string[] dateParts = null;

    for(int i = 0; i < _dataSplit.Length; i += 3) {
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


        if(i == 0) {
            eventDateDataDisplay[i].SetActive(true);
            eventDateNameDisplay[i].text = _dataSplit[i];
            eventDateDisplay[i].text = _dataSplit[i + 1];
            eventLocationDisplay[i].text = _dataSplit[i + 2];
        } else {
            eventDateDataDisplay[i / 3].SetActive(true);
            eventDateNameDisplay[i / 3].text = _dataSplit[i];
            eventDateDisplay[i / 3].text = _dataSplit[i + 1];
            eventLocationDisplay[i / 3].text = _dataSplit[i + 2];
        }
    }
}*/
}
