using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ChangeColor : MonoBehaviour {
    private RegionNameHolder[] countryRegionRenderers;
    public float outlineLightenFactor = 1.5f; // Adjust this factor for the lighter outline color

    void Start() {
        DateManager.Instance.mapChanged += SetCountryRegion;
        DateManager.Instance.nonYearChange += ChangeObjectColorS;
        SetCountryRegion();
        ChangeObjectColorS();
    }

    void SetCountryRegion() {
        countryRegionRenderers = gameObject.GetComponentsInChildren<RegionNameHolder>();
        for(int i = 0; i < countryRegionRenderers.Length; i++) {
            for(int j = 0; countryRegionRenderers[i].regions.Length > j; j++) {
                countryRegionRenderers[i].regionIndex[j] = DateManager.Instance._currentData.GetCountryRegionIndex(countryRegionRenderers[i].regions[j]);
                if(countryRegionRenderers[i].regionIndex[j] == -1) {
                    if(j == 0) {
                        string parentName = countryRegionRenderers[i].gameObject.transform.parent.name;
                        if(parentName != "World County Cut") {
                            countryRegionRenderers[i].regionIndex[0] = DateManager.Instance._currentData.GetCountryRegionIndex(parentName);
                        } else {
                            countryRegionRenderers[i].regionIndex[0] = DateManager.Instance._currentData.GetCountryRegionIndex(countryRegionRenderers[i].gameObject.name);
                        }
                    } else {
                        countryRegionRenderers[i].regionIndex[j] = countryRegionRenderers[i].regionIndex[0];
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
                        Debug.Log("NoKey" + countryRegionRenderers[0]);
                    }
                }
            }
        }
    }
}
