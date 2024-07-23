using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ChangeColor : MonoBehaviour {
    private RegionNameHolder[] countryRegionRenderers;

    void Start() {
        countryRegionRenderers = gameObject.GetComponentsInChildren<RegionNameHolder>();
        DateManager.Instance.mapChanged += SetCountryRegion;
        DateManager.Instance.nonYearChange += ChangeObjectColorS;
        DateManager.Instance.loadedNewData += ChangeObjectColorS;
        SetCountryRegion();
        ChangeObjectColorS();
    } 

    void SetCountryRegion() {
        for(int i = 0; i < countryRegionRenderers.Length; i++) {
            for(int j = 0; countryRegionRenderers[i].regions.Length > j; j++) {
                if(countryRegionRenderers[i].regions[j] != "Edge") {
                    countryRegionRenderers[i].regionIndex[j] = DateManager.Instance._currentData.GetCountryRegionIndex(countryRegionRenderers[i].regions[j]);
                    if(countryRegionRenderers[i].regionIndex[j] == -1) {
                        countryRegionRenderers[i].regionIndex[j] = DateManager.Instance._currentData.GetCountryRegionIndex(countryRegionRenderers[i].defaultIndex);
                        if(countryRegionRenderers[i].regionIndex[j] == -1) {
                            countryRegionRenderers[i].regionIndex[j] = DateManager.Instance._currentData.GetCountryRegionIndex(countryRegionRenderers[i].gameObject.name);
                            if(countryRegionRenderers[i].regionIndex[j] == -1) {
                                countryRegionRenderers[i].regionIndex[j] = DateManager.Instance._currentData.GetCountryRegionIndex(countryRegionRenderers[i].transform.parent.name);
                                if(countryRegionRenderers[i].regionIndex[j] == -1) {
                                    Debug.Log(countryRegionRenderers[i].regions[j] + "     Returns -1     " + countryRegionRenderers[i].gameObject.name);
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    void ChangeObjectColorS() {
        int _currentDay = DateManager.selectedDay;

        for(int i = 0; i < countryRegionRenderers.Length; i++) {
            for(int q = 0; q < countryRegionRenderers[i].regions.Length; q++) {
                if(q != countryRegionRenderers[i].borderIndex) {
                    if(countryRegionRenderers[i].regionIndex[q] != -1) {
                        if(countryRegionRenderers[i].myRenderer.materials.Length > q) {
                            countryRegionRenderers[i].myRenderer.materials[q].color = DateManager.Instance._currentData.GetColor(countryRegionRenderers[i].regionIndex[q], _currentDay);
                        } else {
                            Debug.LogError(countryRegionRenderers[i].name);
                        }
                        //Color outlineColor = countryRegionRenderers[i].myRenderer.materials[q].color * outlineLightenFactor;
                        //countryRegionRenderers[i].myRenderer.materials[q].SetColor("_ColorOutline", outlineColor);
                    } else {
                        countryRegionRenderers[i].myRenderer.materials[q].color = DateManager.Instance._currentData.defaultColor;
                        Debug.Log("NoKey" + countryRegionRenderers[0]);
                    }
                }
            }
        }
    }
}
