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
    public List<List<string>> countryNames = new List<List<string>>();

    private DateTime currentDate;

    public delegate void DateChanged();
    public DateChanged nonYearChange;

    public delegate void YearChanged();
    public YearChanged yearChanged;

    public float dateSliderValue;

    public delegate void MapChanged();
    public MapChanged mapChanged;


    public delegate void LoadedNewData();
    public LoadedNewData loadedNewData;

    SheetsLoader myLoader;

    public delegate void ResetScrollRect();
    public ResetScrollRect resetScrollRect;

    public delegate void RebuildScrollRect();
    public RebuildScrollRect rebuildScrollRect;

    public delegate void SelectedCountryChanged();
    public SelectedCountryChanged selectedCountryChanged;

    public delegate void EneblePanel(int panel);
    public EneblePanel eneblePanel;

    public delegate void DisablePanel();
    public DisablePanel disablePanel;

    private int _currentlySelectedCountryIndex;
    public int currentlySelectedCountryIndex {
        set {
            _currentlySelectedCountryIndex = value;
            if(selectedCountryChanged != null) {
                selectedCountryChanged.Invoke();
                resetScrollRect.Invoke();
            }
        }

        get { return _currentlySelectedCountryIndex; }
    }

    public delegate void SelectedRegionChanged();
    public SelectedRegionChanged selectedRegionChanged;
    private int _currentlySelectedRegionIndex;
    public int currentlySelectedRegionIndex {
        set {
            _currentlySelectedRegionIndex = value;
            if(selectedRegionChanged != null) {
                selectedRegionChanged.Invoke();
                resetScrollRect.Invoke();
            }
        }

        get { return _currentlySelectedRegionIndex; }
    }
    public bool CountrySelected {
        get {
            if(_currentlySelectedCountry == null) {
                return false;
            } else {
                return true;
            }
        }
    }

    public bool noConnectionTest;

    private CountrySelector _currentlySelectedCountry;
    public CountrySelector currentlySelectedCountry {
        set {
            if(_currentlySelectedCountry != null) {
                _currentlySelectedCountry.DeSelectCountryBorder();
            }
            if(!GUIManager.Instance.CursorOutsideUIArea() && value == null || _currentlySelectedCountry == value) {
                _currentlySelectedCountry = null;
                return;
            }
            _currentlySelectedCountry = value;
            if(_currentlySelectedCountry != null) {
                _currentlySelectedCountry.SelectCountryBorder();
                eneblePanel.Invoke(0);
                currentlySelectedCountryIndex = liveCountryInfoData.GetCountryRegionIndex(_currentlySelectedCountry.name);
            } else {
                disablePanel.Invoke();
            }
        }
        get { return _currentlySelectedCountry; }
    }

    public DateTime CurrentDate {
        set {
            DateTime _oldDateTime = currentDate;
            currentDate = value;

            if(_oldDateTime.Year != value.Year) {
                if(value.Month != _oldDateTime.Month || value.Day != _oldDateTime.Day) {
                    if(nonYearChange != null) {
                        nonYearChange.Invoke();
                    }
                }
                if(yearChanged != null) {
                    yearChanged.Invoke();
                }
            } else if(value.Month != _oldDateTime.Month || value.Day != _oldDateTime.Day) {
                if(nonYearChange != null) {
                    nonYearChange.Invoke();
                }
            }
        }
        get {
            return currentDate;
        }
    }
    public static int selectedDay;

    private int currentDataIndex = 0;
    public int _currentDataIndex {
        set {
            if(currentDataIndex != value) {

                currentDataIndex = value;
                for(int i = 0; i < liveData.Length; i++) {
                    if(currentDataIndex > liveData.Length - 1) {
                        currentDataIndex = 0;
                    }
                    Debug.Log(liveData[currentDataIndex].countryRegionName[1]);
                    if(liveData[currentDataIndex].countryRegionName[1].ToLower() == "stop") {
                        currentDataIndex++;
                    } else {
                        break;
                    }
                }
                mapChanged.Invoke();
                nonYearChange.Invoke();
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
        if(_currentDataIndex == liveData.Length - 1) {
            _currentDataIndex = 0;
        } else {
            _currentDataIndex++;
        }
    }
    [SerializeField] private GameObject _parent;

    private Dictionary<string, CountrySelector> _countrySelectors = new Dictionary<string, CountrySelector>();


    private void Awake() {
        myLoader = GetComponent<SheetsLoader>();
        LoadData();

        var _selectors = _parent.GetComponentsInChildren<CountrySelector>(includeInactive: true);
        foreach(var _selector in _selectors) {
            var _name = _selector.gameObject.name.ToLower();
            if(!_countrySelectors.ContainsKey(_name)) {
                _countrySelectors.Add(_name, _selector);
            } else {
                Debug.LogWarning($"Duplicate GameObject name under parent: {_name}");
            }
        }
    }

    public void SetSelectorWithName(string name) {
        currentlySelectedCountry = _countrySelectors.TryGetValue(name.ToLower(), out var _selector) ? _selector : null;
    }

    public void LoadData() {
        //ColorIndexData[] newColorIndexData = Resources.LoadAll<ColorIndexData>("/Data/Download/ColorMapData"); ;
        //liveData = Resources.LoadAll<ColorIndexData>("/Data/Download/ColorMapData");
        //liveCountryInfoData = Resources.Load<CountryInfoData>("Data/Download/CountryInfoData");
        //CountryInfoData newCountryInfoData = Resources.Load<CountryInfoData>("Data/Download/CountryInfoData");
        //if(liveData.Length == 0 || liveCountryInfoData == null) {
        //LoadBackupData();
        //}
        StartCoroutine(LoadNewData());
    }

    private IEnumerator LoadNewData() {
        CountryInfoData newData = ScriptableObject.CreateInstance<CountryInfoData>();


        myLoader.LoadCountryInfoData(liveCountryInfoData.mykey, newData);
        while(!SheetsLoader.loadComplete) {
            yield return null;
        }
        SheetsLoader.loadComplete = false;
        if(noConnectionTest == false) {
            if(liveCountryInfoData.countryRegionName.Count > 0 && newData.countryRegionName.Count > 0 && liveCountryInfoData.countryRegionName[0] == newData.countryRegionName[0]) {
                liveCountryInfoData.data = newData.data;
                liveCountryInfoData.SetDirty();
                //EditorUtility.SetDirty(liveCountryInfoData);
                Debug.Log("CountryInfoData Accepted");
            } else {
                Debug.LogError("LoadUnsuccesfull");
            }
        }


        ColorIndexData newColorData;

        for(int i = 0; i < liveData.Length; i++) {
            newColorData = ScriptableObject.CreateInstance<ColorIndexData>();

            myLoader.LoadColorIndexData(liveData[i].myKey, newColorData);
            //newColorData.colorInfo = liveData[i].colorInfo;
            //newColorData.gradient = liveData[i].gradient;
            //newColorData.defaultColor = liveData[i].defaultColor;
            // newColorData.mapName = liveData[i].mapName;

            while(!SheetsLoader.loadComplete) {
                yield return new WaitForEndOfFrame();
            }

            SheetsLoader.loadComplete = false;
            if(noConnectionTest == false) {
                if(liveData[i].countryRegionName.Count > 0 && newColorData.countryRegionName.Count > 0 && liveData[i].countryRegionName[0] == newColorData.countryRegionName[0]) {
                    liveData[i].reasoning = newColorData.reasoning;
                    liveData[i].countryRegionName = newColorData.countryRegionName;
                    liveData[i].animationCurves = newColorData.animationCurves;
                    liveData[i].SetDirty();
                    Debug.Log("ColorIndexData Accepted");
                } else {
                    Debug.LogError("LoadUnsuccesfull");
                }
            }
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
