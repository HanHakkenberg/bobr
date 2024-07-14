using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventListEditor : BaseEditor {
    public int startAmount = 10;
    public int splitAmount = 4;
    public GameObject listRowPrefab;
    private List<ATMUIHolder> listRows = new List<ATMUIHolder>();
    public EventGraphEditor myEventGraphEditor;

    public override void Initialize() {
        for(int i = 0; i < startAmount; i++) {
            CreateRow();
        }

        DateManager.Instance.yearChanged += CountryChanged;

        base.Initialize();
    }

    public override void CountryChanged() {
        ResetList();
        base.CountryChanged();

        string[] _preDataSplit = myCountryInfoData.data[myCountryIndex].Replace(Utils.NewLineString(), "").Split(">");
        string _currentYearString = DateManager.Instance.CurrentDate.Year.ToString();
        if(_preDataSplit[0] == "") {
            isEmpty.Invoke();
            return;
        }
        isNotEmpty.Invoke();

        for(int i = 1; i < _preDataSplit.Length; i++) {
            if(_preDataSplit[i].Substring(0, 4) == _currentYearString) {
                Debug.Log("1");
                _preDataSplit[0] += _preDataSplit[i].Replace(_currentYearString, "");
                break;
            }
        }

        string[] _dataSplit = _preDataSplit[0].Split('|');
        SetList(_dataSplit);
        myEventGraphEditor.FillEventAndHolidayData(_dataSplit);

        hasChanged.Invoke();
    }

    public override void RegionChanged() {
        ResetList();
        base.RegionChanged();

        string _listData = myCountryInfoData.data[myRegionIndex];

        if(_listData == "") {
            _listData = myCountryInfoData.data[myCountryIndex];
        }

        string[] _preDataSplit = _listData.Replace(Utils.NewLineString(), "").Split(">");
        string _currentYearString = DateManager.Instance.CurrentDate.Year.ToString();

        if(_preDataSplit[0] == "") {
            isEmpty.Invoke();
            return;
        }
        isNotEmpty.Invoke();

        for(int i = 1; i < _preDataSplit.Length; i++) {
            if(_preDataSplit[i].Substring(0, 4) == _currentYearString) {
                _preDataSplit[0] += _preDataSplit[i].Replace(_currentYearString, "");
                break;
            }
        }

        string[] _dataSplit = _preDataSplit[0].Split('|');
        SetList(_dataSplit);
        myEventGraphEditor.FillEventAndHolidayData(_dataSplit);
         
        hasChanged.Invoke();
    }

    public void SetList(string[] _dataSplit) {
        Debug.Log("3");

        if(_dataSplit.Length % splitAmount == 1 && _dataSplit.Length > 2) {
            Debug.Log("4");

            for(int i = 0; i < _dataSplit.Length - 1; i += splitAmount) {

                if((_dataSplit.Length / splitAmount) - listRows.Count > 0) {
                    CreateRow();
                    Debug.Log("Had To Add One To List:" + myDataType);
                }

                if(i > _dataSplit.Length) {
                    break;
                }

                for(int plus = 0; plus < splitAmount; plus++) {
                    Debug.Log("5");
                    listRows[i / splitAmount].SetHolderData(plus, _dataSplit[i + plus], false);
                }
            }
        } else {
            Debug.Log(_dataSplit.Length);
            Debug.Log("Atm's are incorrectly filled in");
        }
    }
    private void ResetList() {
        foreach(var row in listRows) {
            row.gameObject.SetActive(false);
        }
    }

    private void CreateRow() {
        GameObject inst = Instantiate(listRowPrefab, gameObject.transform);
        listRows.Add(inst.GetComponent<ATMUIHolder>());
    }
}
