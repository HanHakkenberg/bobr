using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class ListEditor : BaseEditor {
    public int startAmount = 10;
    public int splitAmount = 4;
    public GameObject listRowPrefab;
    private List<ATMUIHolder> listRows = new List<ATMUIHolder>();

    public override void Initialize() {
        for(int i = 0; i < startAmount; i++) {
            CreateRow();
        }

        base.Initialize();
    }

    public override void CountryChanged() {
        ResetList();
        base.CountryChanged();
        string[] _dataSplit = myCountryInfoData.data[myCountryIndex].Split('|');
        if(_dataSplit.Length % splitAmount == 1 && _dataSplit.Length > 2) {
            for(int i = 0; i < _dataSplit.Length - 1; i += 4) {
                if((i % splitAmount) - listRows.Count > 0) {
                    CreateRow();
                    Debug.Log("Had To Add One To List:" + myDataType);
                }
                if(i > _dataSplit.Length) {
                    break;
                }

                listRows[i / 4].SetHolderData(_dataSplit[i], _dataSplit[i + 1], _dataSplit[i + 2], _dataSplit[i + 3]);
            }
        } else {
            Debug.Log("Atm's are incorrectly filled in");
        }


        hasChanged.Invoke();
    }

    public override void RegionChanged() {
        ResetList();
        base.RegionChanged();
        string _listData = myCountryInfoData.data[myRegionIndex];

        if(_listData == "") {
            _listData = myCountryInfoData.data[myCountryIndex];
        }

        string[] _dataSplit = myCountryInfoData.data[myRegionIndex].Split('|');
        if(_dataSplit.Length % splitAmount == 1 && _dataSplit.Length > 2) {
            for(int i = 0; i < _dataSplit.Length - 1; i += 4) {
                if((i % splitAmount) - listRows.Count > 0) {
                    CreateRow();
                    Debug.Log("Had To Add One To List:" + myDataType);
                }
                if(i > _dataSplit.Length) {
                    break;
                }

                listRows[i / 4].SetHolderData(_dataSplit[i], _dataSplit[i + 1], _dataSplit[i + 2], _dataSplit[i + 3]);
            }
        } else {
            Debug.Log("Atm's are incorrectly filled in");
        }

        hasChanged.Invoke();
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