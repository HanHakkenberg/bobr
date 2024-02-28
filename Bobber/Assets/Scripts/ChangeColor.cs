using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ChangeColor : MonoBehaviour {
    private Renderer[] countryRegionRenderers;
    private string[] countryRegionNames;
    private int[] countryRegionIndexes;

    void Start() {
        DateManager.Instance.myDelegate += SetCountryRegion;
        SetCountryRegion();
    }

    void Update() {
        if(DateManager.Instance.updateMap) {
            ChangeObjectColorS();
            DateManager.Instance.updateMap = false;
        }
    }

    void SetCountryRegion() {
        countryRegionRenderers = gameObject.GetComponentsInChildren<Renderer>();
        countryRegionNames = new string[countryRegionRenderers.Length];
        countryRegionIndexes = new int[countryRegionRenderers.Length];
        for(int i = 0; i < countryRegionRenderers.Length; i++) {
            countryRegionNames[i] = countryRegionRenderers[i].name;
            int newIndex = DateManager.Instance._currentData.GetCountryRegionIndex(countryRegionNames[i]);
            if(newIndex == -1) {
                string parentName = countryRegionRenderers[i].gameObject.transform.parent.name;
                if(parentName != "World County Cut") {
                    newIndex = DateManager.Instance._currentData.GetCountryRegionIndex(parentName);
                }
            }
            countryRegionIndexes[i] = newIndex;
        }
    }

    void ChangeObjectColorS() {
        int _currentDay = DateManager.selectedDay;
        for(int i = 0; i < countryRegionRenderers.Length; i++) {
            string _currentCountryRegion = countryRegionNames[i];

            if(countryRegionIndexes[i] != -1) {
                countryRegionRenderers[i].material.color = DateManager.Instance._currentData.GetColor(countryRegionIndexes[i], _currentDay);
            } else {
                Debug.Log("NoKey" + _currentCountryRegion);
            }
        }
    }

    int GetCurrentDayOfYear() {
        return System.DateTime.Now.DayOfYear;
    }
}
