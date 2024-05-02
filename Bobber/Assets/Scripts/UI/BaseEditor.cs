using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BaseEditor : MonoBehaviour {
    public enum DataType {
        Continent,
        Regions,
        RegionDescription,
        Plug,
        Voltage,
        Currency,
        CurrencyIcon,
        CurrencyInfo,
        ATMInformation,
        TheGood,
        TheBad,
        TheUgly,
        SimcardInfo,
        SimcardCompanies,
        NationalDish,
        localCuisine,
        TaxiAndFoodApps,
        TippingCulture,
        TransportInfo,
        TransportLink,
        DrivingInformation,
        CommonScams,
        Heathcare,
        Clothing,
        TapWater,
        SoloFemaleTraveler,
        EventsAndHolidays,
        CountryName
    }
    public DataType myDataType;
    public int index;
    public int myRegionIndex;
    public int myCountryIndex;
    public UnityEvent hasChanged;
    public UnityEvent isEmpty;
    public UnityEvent isNotEmpty;
    internal CountryInfoData myCountryInfoData;

    public bool changeOnRegionChange;
    public bool useCountyIfEmpty = false;


    void Start() {
        Initialize();
    }

    public virtual void Initialize() {
        DateManager.Instance.selectedCountryChanged += CountryChanged;
        DateManager.Instance.loadedNewData += LoadNewData;

        myCountryInfoData = DateManager.Instance.liveCountryInfoData;
        if(changeOnRegionChange) {
            DateManager.Instance.selectedRegionChanged += RegionChanged;
        }

        LoadNewData();

        if(DateManager.Instance.CountrySelected) {
            CountryChanged();
        }
    }

    private void OnDestroy() {
        DateManager.Instance.selectedCountryChanged -= CountryChanged;
        DateManager.Instance.loadedNewData -= LoadNewData;

        DateManager.Instance.selectedCountryChanged -= CountryChanged;
        if(changeOnRegionChange) {
            DateManager.Instance.selectedRegionChanged -= RegionChanged;
        }
    }

    public virtual void CountryChanged() {
        myCountryIndex = index + myCountryInfoData.amountOfRows * DateManager.Instance.currentlySelectedCountryIndex;
    }

    public virtual void RegionChanged() {
        myRegionIndex = index + myCountryInfoData.amountOfRows * DateManager.Instance.currentlySelectedRegionIndex;
    }

    public void LoadNewData() {
        myCountryInfoData = DateManager.Instance.liveCountryInfoData;
        for(int i = 0; i < myCountryInfoData.dataCollomName.Count; i++) {
            if(myCountryInfoData.dataCollomName[i] == myDataType.ToString()) {
                index = i;
                return;
            }
        }

        Debug.LogError(myDataType.ToString() + " Does not exist!");
    }

    public virtual void CheckIfEmpty() {

    }
}
