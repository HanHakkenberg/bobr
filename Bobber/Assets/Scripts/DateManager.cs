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
    public delegate void MapChanged();
    public delegate void SelectedCountryChanged();
    public MapChanged mapChanged;
    public SelectedCountryChanged selectedCountryChanged;

    public GameObject _currentlySelectedCountry;
    public GameObject currentlySelectedCountry {
        set {
            if(!GUIManager.Instance.CursorOutsideUIArea() && value == null) {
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
                mapChanged.Invoke();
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
        string path = "Assets/Resources/Data/Download/CountryInfoData.asset";
        Loader myLoader = GetComponent<Loader>();

        CountryInfoData existingData = Resources.Load<CountryInfoData>(path);
        if(existingData != null)
            Destroy(existingData);

        CountryInfoData newData = ScriptableObject.CreateInstance<CountryInfoData>();

        AssetDatabase.CreateAsset(newData, path);


        myLoader.LoadCountryInfoData(liveCountryInfoData.mykey, newData);
        while(!Loader.loadComplete) {
            yield return null;
        }
        Loader.loadComplete = false;
        liveCountryInfoData = newData;



        ColorIndexData newColorData;
        ColorIndexData existingColorData;
        ColorIndexData countryColorData;

        for(int i = 0; i < liveData.Length; i++) {
            path = "Assets/Resources/Data/Download/ColorMapData/" + liveData[i].name + ".asset";
            existingColorData = Resources.Load<ColorIndexData>(path);

            if(existingColorData != null)
                Destroy(existingColorData);

            newColorData = ScriptableObject.CreateInstance<ColorIndexData>();

            AssetDatabase.CreateAsset(newColorData, path);

            myLoader.LoadColorIndexData(liveData[i].myKey, newColorData);
            while(!Loader.loadComplete) {
                yield return null;
            }
            Loader.loadComplete = false;
            newColorData.colorNames = liveData[i].colorNames;
            newColorData.gradient = liveData[i].gradient;
            newColorData.defaultColor = liveData[i].defaultColor;
            liveData[i] = newColorData;
        }

        AssetDatabase.Refresh();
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
