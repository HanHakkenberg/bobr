using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using Unity.Collections;

public class DateManager : MonoBehaviour {

    private DateTime currentDate;
    public DateTime CurrentDate {
        set {
            updateMap = true;
            currentDate = value;
        }
        get {
            return currentDate;
        }
    }
    public static int selectedDay;

    private int currentData = 0;
    public ColorIndexData _currentData {
        get {
            if(currentData < backupData.Count) {
                return backupData[currentData];
            } else {
                return backupData[0];
                Debug.LogError("Data Index Too High");
            }
        }
    }
    //public int currentData
    public bool updateMap = false;
    public List<ColorIndexData> backupData = new List<ColorIndexData>();

    private static DateManager instance;
    public static DateManager Instance {
        get {
            if(instance == null) {
                instance = FindObjectOfType<DateManager>();
                if(instance == null) {
                    GameObject obj = new GameObject();
                    obj.name = typeof(DateManager).Name;
                    instance = obj.AddComponent<DateManager>();
                }
                instance.SetDate();
            }
            return instance;
        }
    }

    public void NextMap() {
        updateMap = true;
        if(currentData == backupData.Count - 1) {
            currentData = 0;
        } else {
            currentData++;
        }
    }

    private void SetDate() {
        currentDate = DateTime.Now;
    }

    public TimeSpan GetDateDifference(DateTime date1, DateTime date2) {
        return date1 - date2;
    }

    public string FormatDate(DateTime date, string format) {
        return date.ToString(format);
    }
}
