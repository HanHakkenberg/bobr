using System.Collections.Generic;
using UnityEngine;

public class ListEditor : BaseEditor {
    public int startAmount = 10;
    public int splitAmount = 4;
    public GameObject listRowPrefab;
    private List<ATMUIHolder> listRows = new List<ATMUIHolder>();
    public bool hasExtraInfo;
    public List<string> replaceList = new List<string>();

    public override void Initialize() {
        for(int i = 0; i < startAmount; i++) {
            CreateRow();
        }

        base.Initialize();
    }

    public override void CountryChanged() {
        ResetList();
        base.CountryChanged();

        string[] _dataSplit = myCountryInfoData.data[myCountryIndex].Replace(Utils.NewLineString(), "").Split('|');
        for(int i = 0; i < _dataSplit.Length; i++) {
            for(int z = 0; z < replaceList.Count; z++) {
                _dataSplit[i] = _dataSplit[i].Replace(replaceList[z], "<sprite index=" + z + ">");
            }
        }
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
        for(int i = 0; i < _dataSplit.Length; i++) {
            for(int z = 0; z < replaceList.Count; z++) {
                _dataSplit[i] = _dataSplit[i].Replace(replaceList[z], "<sprite index=" + z + ">");
            }
        }
        SetList(_dataSplit);

        hasChanged.Invoke();
    }

    public void SetList(string[] _dataSplit) {
        if(_dataSplit.Length % splitAmount == 1 && _dataSplit.Length > 2) {
            for(int i = 0; i < _dataSplit.Length - 1; i += splitAmount) {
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