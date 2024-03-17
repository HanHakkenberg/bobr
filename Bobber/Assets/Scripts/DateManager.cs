using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using Unity.Collections;
using UnityEditor;
using System.Linq;
using static DateManager;

public class DateManager : MonoBehaviour {

    private DateTime currentDate;

    public delegate void DateChanged();
    public DateChanged dateChanged;

    public float dateSliderValue;

    public delegate void MapChanged();
    public MapChanged mapChanged;

    public delegate void SelectedCountryChanged();
    public SelectedCountryChanged selectedCountryChanged;

    public delegate void SelectedCityyChanged();
    public SelectedCityyChanged selectedCityyChanged;

    Loader myLoader;

    public bool cityModeEnebled = false;

    public GameObject _currentlySelectedCountry;
    public GameObject currentlySelectedCountry {
        set {
            if(!GUIManager.Instance.CursorOutsideUIArea() && value == null || _currentlySelectedCountry == value || cityModeEnebled == true) {
                return;
            }
            _currentlySelectedCountry = value;
            selectedCountryChanged.Invoke();
        }
        get { return _currentlySelectedCountry; }
    }

    public GameObject _currentlySelectedCity;
    public GameObject currentlySelectedCity {
        set {
            if(!GUIManager.Instance.CursorOutsideUIArea() && value == null || _currentlySelectedCity == value || cityModeEnebled == false) {
                return;
            }
            _currentlySelectedCity = value;
            selectedCityyChanged.Invoke();
        }
        get { return _currentlySelectedCity; }
    }


    public DateTime CurrentDate {
        set {
            currentDate = value;
            if(dateChanged != null) {
                dateChanged.Invoke();
            }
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
                mapChanged.Invoke();
                dateChanged.Invoke();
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
                return liveData[0];
            }
        }
    }
    public bool updateMap = false;
    public ColorIndexData[] liveData;
    public CountryInfoData liveCountryInfoData;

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
        myLoader = GetComponent<Loader>();
        LoadData();
    }

    public void LoadData() {
        liveData = Resources.LoadAll<ColorIndexData>("/Data/Download/ColorMapData");
        liveCountryInfoData = Resources.Load<CountryInfoData>("Data/Download/CountryInfoData");
        if(liveData.Length == 0 || liveCountryInfoData == null) {
            LoadBackupData();
        }
        StartCoroutine(LoadNewData());
    }

    private IEnumerator LoadNewData() {
        CountryInfoData newData = ScriptableObject.CreateInstance<CountryInfoData>();


        myLoader.LoadCountryInfoData(liveCountryInfoData.mykey, newData);
        while(!Loader.loadComplete) {
            yield return null;
        }
        Loader.loadComplete = false;
        liveCountryInfoData = newData;



        ColorIndexData newColorData;

        for(int i = 0; i < liveData.Length; i++) {
            newColorData = ScriptableObject.CreateInstance<ColorIndexData>();

            myLoader.LoadColorIndexData(liveData[i].myKey, newColorData);
            newColorData.colorNames = liveData[i].colorNames;
            newColorData.gradient = liveData[i].gradient;
            newColorData.defaultColor = liveData[i].defaultColor;

            while(!Loader.loadComplete) {
                yield return null;
            }
            Loader.loadComplete = false;
            liveData[i] = newColorData;
        }
    }

    private void SetDate() {
        currentDate = DateTime.Now;
    }

    private void LoadBackupData() {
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
