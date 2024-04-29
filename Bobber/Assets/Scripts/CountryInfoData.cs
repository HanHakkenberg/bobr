using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CountryInfoData", menuName = "ScriptableObjects/CountryInfoData", order = 1)]
public class CountryInfoData : ScriptableObject {
    public string mykey;

    public List<string> countryRegionName = new List<string>();

    public List<string> plugInfo = new List<string>();
    public List<string> VoltageInfo = new List<string>();

    public List<string> currency = new List<string>();
    public List<string> currencySymbol = new List<string>();
    public List<string> currencyInfo = new List<string>();

    public List<string> continentInfo = new List<string>();
    public List<string> countryRegions = new List<string>();
    public List<string> regionDiscription = new List<string>();

    public List<string> nationalDish = new List<string>();

    public List<string> atmInformation = new List<string>();

    public List<string> transportInfo = new List<string>(); 
    public List<string> transportLink = new List<string>();

    public List<string> carAndRentalInfo = new List<string>();

    public List<string> TheGood = new List<string>();
    public List<string> TheBad = new List<string>();
    public List<string> TheUgly = new List<string>();

    public List<string> simcardInfo = new List<string>();
    public List<string> simcardCompanies = new List<string>();

    public List<string> eventsAndHolidays = new List<string>();

    public List<string> commonScams = new List<string>();


    public List<string> dataCollomName = new List<string>();
    public List<string> data = new List<string>();
    public int amountOfRows = 0;

    public int GetCountryRegionIndex(string _countryRegion) {
        return FindStringIndex(_countryRegion.ToLower());
    }

    public bool ContainsKey(string _toCheck) {
        if(FindStringIndex(_toCheck.ToLower()) == -1) {
            return false;
        } else {
            return true;
        }
    }

    int FindStringIndex(string searchString) {
        // Iterate through the list to find the index of the search string
        for(int i = 0; i < countryRegionName.Count; i++) {
            if(countryRegionName[i] == searchString) {
                // Return the index if the string is found
                return i;
            }
        }

        // Return -1 if the string is not found
        return -1;
    }
}