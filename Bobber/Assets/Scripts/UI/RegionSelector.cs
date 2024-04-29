using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RegionSelector : BaseEditor {
    private string[] regions;
    private int regionIndex = 0;

    public override void CountryChanged() {
        base.CountryChanged();
        regionIndex = 0;

        regions = myCountryInfoData.data[myCountryIndex].Split('|');

        if(regions.Length == 0) {
            regions = new string[1];
            regions[0] = myCountryInfoData.countryRegions[myCountryIndex];
        }
    }

    public void NextRegion(bool toAdd) {
        if(toAdd) {
            regionIndex++;
        } else {
            regionIndex--;
        }

        if(regionIndex == regions.Length) {
            regionIndex = 0;
        } else if(regionIndex < 0) {
            regionIndex = regions.Length - 1;
        }

        DateManager.Instance.currentlySelectedRegionIndex = DateManager.Instance.liveCountryInfoData.GetCountryRegionIndex(regions[regionIndex]);
    }
}
