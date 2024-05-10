using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventListEditor : BaseEditor {
    public int startAmount = 10;
    public int splitAmount = 4;
    public GameObject listRowPrefab;
    private List<ATMUIHolder> listRows = new List<ATMUIHolder>();
    public bool hasExtraInfo;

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

        string[] _dataSplit = myCountryInfoData.data[myCountryIndex].Replace(Utils.NewLineString(), "").Split('|');
        SetList(_dataSplit);


        hasChanged.Invoke();
    }

    public override void RegionChanged() {
        ResetList();
        base.RegionChanged();

        string _listData = myCountryInfoData.data[myRegionIndex];

        if(_listData == "") {
            _listData = myCountryInfoData.data[myCountryIndex];
        }

        string[] _dataSplit = _listData.Replace(Utils.NewLineString(), "").Split('|');
        SetList(_dataSplit);

        hasChanged.Invoke();
    }

    public void SetList(string[] _dataSplit) {
        string _currentYearString = DateManager.Instance.CurrentDate.Year.ToString();
        Debug.Log(_currentYearString);

        if(_dataSplit.Length % splitAmount == 1 && _dataSplit.Length > 2) {
            for(int i = 0; i < _dataSplit.Length - 1; i += splitAmount) {
                if(_dataSplit[i + splitAmount - 1].Substring(0, 4) == "0000") {
                    string modifiedSubstring = _currentYearString + _dataSplit[i + splitAmount - 1].Substring(4);

                    _dataSplit[i + splitAmount - 1] = modifiedSubstring;
                } else if(_dataSplit[i + splitAmount - 1].Substring(0, 4) != _currentYearString) {
                    return;
                }
                if((_dataSplit.Length / splitAmount) - listRows.Count > 0) {
                    CreateRow();
                    Debug.Log("Had To Add One To List:" + myDataType);
                }
                if(i > _dataSplit.Length) {
                    break;
                }
                if(hasExtraInfo == true) {
                    for(int plus = 0; plus < splitAmount - 1; plus++) {
                        listRows[i / splitAmount].SetHolderData(plus, _dataSplit[i + plus], false);
                    }
                    listRows[i / splitAmount].SetHolderData(splitAmount - 1, _dataSplit[i + splitAmount - 1], true);
                } else {
                    for(int plus = 0; plus < splitAmount; plus++) {
                        listRows[i / splitAmount].SetHolderData(plus, _dataSplit[i + plus], false);
                    }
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
