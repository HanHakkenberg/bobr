using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using Unity.Collections;

public class DateManager : MonoBehaviour {

    private DateTime currentDate;
    public delegate void MyDelegate();
    public MyDelegate myDelegate;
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

    private int currentDataIndex = 0;
    private int _currentDataIndex {
        set {
            if(currentDataIndex != value) {
                currentDataIndex = value;
                myDelegate.Invoke();
            }
        }
        get {
            return currentDataIndex;
        }
    }
    public ColorIndexData _currentData {
        get {
            if(_currentDataIndex < backupData.Count) {
                return backupData[_currentDataIndex];
            } else {
                Debug.LogError("Data Index Too High");
                return backupData[0];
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
        if(_currentDataIndex == backupData.Count - 1) {
            _currentDataIndex = 0;
        } else {
            _currentDataIndex++;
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
