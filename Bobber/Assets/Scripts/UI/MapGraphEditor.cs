using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapGraphEditor : GraphEditor {
    public override void Initialize() {
        base.Initialize();
    }

    public override void CountryChanged() {
        base.CountryChanged();
        ClearMapGraph();
        int newIndex = DateManager.Instance.currentlySelectedCountryIndex;
        if(newIndex == -1) {
            return;
        }

        SetMapGraph(DateManager.Instance._currentData.animationCurves[newIndex].keys);

        hasChanged.Invoke();
    }

    public override void RegionChanged() {
        base.RegionChanged();

        ClearMapGraph();
        int newIndex = DateManager.Instance.currentlySelectedRegionIndex;
        if(newIndex == -1) {
            newIndex = DateManager.Instance.currentlySelectedCountryIndex;
        }
        if(newIndex == -1) {
            return;
        }

        SetMapGraph(DateManager.Instance._currentData.animationCurves[newIndex].keys);
        hasChanged.Invoke();
    }
}
