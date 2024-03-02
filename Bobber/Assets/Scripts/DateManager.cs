using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using Unity.Collections;
using UnityEditor;
using System.Linq;

public class DateManager : MonoBehaviour {

    private DateTime currentDate;
    public delegate void MyDelegate();
    public delegate void SelectedCountryChanged();
    public MyDelegate myDelegate;
    public SelectedCountryChanged selectedCountryChanged;
    public bool canDeselect = true;

    public GameObject _currentlySelectedCountry;
    public GameObject currentlySelectedCountry {
        set {
            if(!canDeselect && value == null) {
                return;
            }
            _currentlySelectedCountry = value;
            selectedCountryChanged.Invoke();
        }
        get { return _currentlySelectedCountry; }
    }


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
            if(_currentDataIndex < liveData.Length) {
                return liveData[_currentDataIndex];
            } else {
                Debug.LogError("Data Index Too High");
                return liveData[0];
            }
        }
    }
    public bool updateMap = false;
    public ColorIndexData[] liveData;
    public CountryInfoData liveCountryInfoData;

    private bool useBackup;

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
        if(_currentDataIndex == liveData.Length - 1) {
            _currentDataIndex = 0;
        } else {
            _currentDataIndex++;
        }
    }

    private void Awake() {
        if(liveData.Length == 0 || liveCountryInfoData == null) {
            LoadData();
        }
    }

    public void LoadData() {
        liveData = Resources.LoadAll<ColorIndexData>("Assets/Resources/Data/Downloaded/ColorMapData");
        liveCountryInfoData = AssetDatabase.LoadAssetAtPath<CountryInfoData>("Assets/Resources/Data/Downloaded/CountryInfoData.asset");
        if(liveData.Length == 0 || liveCountryInfoData == null) {
            LoadBackupData();
        }
    }

    private void SetDate() {
        currentDate = DateTime.Now;
    }

    private void LoadBackupData() {
        //liveData = (ColorIndexData[])Resources.LoadAll("Assets/ColorData/Backup/ColorMapData");
        liveData = Resources.LoadAll<ColorIndexData>("Data/Backup/ColorMapData");
        liveCountryInfoData = Resources.Load<CountryInfoData>("Data/Backup/CountryInfoData");
    }

    public TimeSpan GetDateDifference(DateTime date1, DateTime date2) {
        return date1 - date2;
    }

    public string FormatDate(DateTime date, string format) {
        return date.ToString(format);
    }
}
