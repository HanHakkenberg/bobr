using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Assertions;

public class Loader : MonoBehaviour {

    private int progress = 0;
    List<string> countryRegions = new List<string>();
    public static bool loadComplete = false;
    private ColorIndexData currentEddit;
    private CountryInfoData currentEdditCountryInfo;
    private float amountOfColors;

    public enum KindOfInfo {
        Continent = 1,
        Regions = 2,
        RegionsDescription = 3,
        Plug = 4,
        Voltage = 5,
        Currency = 6,
        CurrencyIcon = 7,
        CurrencyInfo = 8,
        ATMInformation = 9,
        TheGood = 10,
        TheBad = 11,
        TheUgly = 12,
        SimcardInfo = 13,
        SimcardCompanies = 14,
        NationalDish = 15,
        localCuisine = 16,
        TaxiAndFoodApps = 17,
        TippingCulture = 18,
        TransportInfo = 19,
        TransportLink = 20,
        DrivingInformation = 21,
        Commonscams = 22,
        Heathcare = 23,
        Clothing = 24,
        TapWater = 25,
        SoloFemaleTraveler = 26,
        EventsAndHolidays = 27,
    }

    public KindOfInfo kindOfInfo;

    public enum DataType {
        ColorIndexData,
        CountryInfoData
    }

    public DataType currentDataType;

    public void Load(DataType dataType) {
        StartCoroutine(CSVDownloader.DownloadData(AfterDownload, dataType));
        StartCoroutine(CSVDownloader.DownloadData(AfterDownload, dataType));
    }

    public void AfterDownload(string data, DataType dataType) {
        if(null == data) {
            Debug.LogError("Was not able to download data or retrieve stale data.");
            // TODO: Display a notification that this is likely due to poor internet connectivity
            //       Maybe ask them about if they want to report a bug over this, though if there's no internet I guess they can't
        } else {
            StartCoroutine(ProcessData(data, AfterProcessData));
        }
    }
    #region Country Info Data
    public void LoadColorIndexDataInstantly(string key, ColorIndexData currentColorIndexData) {
        currentDataType = DataType.ColorIndexData;
        currentEddit = currentColorIndexData;
        currentEddit.countryRegionName.Clear();
        currentEddit.animationCurves.Clear();
        CSVDownloader.InstantDownloadData(InstantAfterDownload, key);
        currentEddit.SetDirty();
    }

    public void LoadCountryInfoDataInstantly(string key, CountryInfoData _currentCountryInfoData) {
        currentDataType = DataType.CountryInfoData;
        currentEdditCountryInfo = _currentCountryInfoData;
        currentEdditCountryInfo.countryRegionName.Clear();
        CSVDownloader.InstantDownloadData(InstantAfterDownload, key);
        currentEdditCountryInfo.SetDirty();
    }
    #endregion

    #region Color Index Data
    #endregion
    public void InstantAfterDownload(string data) {
        if(null == data) {
            Debug.LogError("Was not able to download data or retrieve stale data.");
            // TODO: Display a notification that this is likely due to poor internet connectivity
            //       Maybe ask them about if they want to report a bug over this, though if there's no internet I guess they can't
        } else {
            amountOfColors = 0;
            int charcc = 0;
            while(amountOfColors == 0 || charcc == 200) {
                charcc++;
                if(data[charcc] == ',') {
                    Debug.Log(data[charcc - 1]);
                    amountOfColors = int.Parse(data[charcc - 1].ToString()) - 1;
                }
            }
            ProcessDataInstantly(data, AfterProcessData);
        }
    }

    private void AfterProcessData(string errorMessage) {
        if(null != errorMessage) {
            Debug.LogError("Was not able to process data: " + errorMessage);
            // TODO:
        } else {
            if(currentDataType == DataType.ColorIndexData) {
                currentEddit.SetDirty();
            } else {
                currentEdditCountryInfo.SetDirty();
            }
        }
    }

    public IEnumerator ProcessData(string data, System.Action<string> onCompleted) {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();

        //Manager.instance.translator.termData = new TermData.Terms();

        // Line level
        int currLineIndex = 0;
        bool inQuote = false;
        int linesSinceUpdate = 0;
        int kLinesBetweenUpdate = 15;

        // Entry level
        string currEntry = "";
        int currCharIndex = 0;
        bool currEntryContainedQuote = false;
        List<string> currLineEntries = new List<string>();

        // "\r\n" means end of line and should be only occurence of '\r' (unless on macOS/iOS in which case lines ends with just \n)
        char lineEnding = Utils.IsIOS() ? '\n' : '\r';
        int lineEndingLength = Utils.IsIOS() ? 1 : 2;

        while(currCharIndex < data.Length) {
            if(!inQuote && (data[currCharIndex] == lineEnding)) {
                // Skip the line ending
                currCharIndex += lineEndingLength;

                // Wrap up the last entry
                // If we were in a quote, trim bordering quotation marks
                if(currEntryContainedQuote) {
                    currEntry = currEntry.Substring(1, currEntry.Length - 2);
                }

                currLineEntries.Add(currEntry);
                currEntry = "";
                currEntryContainedQuote = false;

                // Line ended
                ProcessLineFromCSV(currLineEntries, currLineIndex, currentDataType);
                currLineIndex++;
                currLineEntries = new List<string>();

                linesSinceUpdate++;
                if(linesSinceUpdate > kLinesBetweenUpdate) {
                    linesSinceUpdate = 0;
                    yield return new WaitForEndOfFrame();
                }
            } else {
                if(data[currCharIndex] == '"') {
                    inQuote = !inQuote;
                    currEntryContainedQuote = true;
                }

                // Entry level stuff
                if(data[currCharIndex] == ',') {
                    if(inQuote) {
                        currEntry += data[currCharIndex];
                    } else {
                        // If we were in a quote, trim bordering quotation marks
                        if(currEntryContainedQuote) {
                            currEntry = currEntry.Substring(1, currEntry.Length - 2);
                        }

                        currLineEntries.Add(currEntry);
                        currEntry = "";
                        currEntryContainedQuote = false;
                    }
                } else {
                    currEntry += data[currCharIndex];
                }

                currCharIndex++;
            }

            progress = (int)((float)currCharIndex / data.Length * 100.0f);
        }
        loadComplete = true;
        onCompleted(null);
    }

    public void ProcessDataInstantly(string data, System.Action<string> onCompleted) {

        //Manager.instance.translator.termData = new TermData.Terms();

        // Line level
        int currLineIndex = 0;
        bool inQuote = false;
        int linesSinceUpdate = 0;
        int kLinesBetweenUpdate = 15;

        // Entry level
        string currEntry = "";
        int currCharIndex = 0;
        bool currEntryContainedQuote = false;
        List<string> currLineEntries = new List<string>();

        // "\r\n" means end of line and should be only occurence of '\r' (unless on macOS/iOS in which case lines ends with just \n)
        char lineEnding = Utils.IsIOS() ? '\n' : '\r';
        int lineEndingLength = Utils.IsIOS() ? 1 : 2;

        while(currCharIndex < data.Length) {
            if(!inQuote && (data[currCharIndex] == lineEnding)) {
                // Skip the line ending
                currCharIndex += lineEndingLength;

                // Wrap up the last entry
                // If we were in a quote, trim bordering quotation marks
                if(currEntryContainedQuote) {
                    currEntry = currEntry.Substring(1, currEntry.Length - 2);
                }

                currLineEntries.Add(currEntry);
                currEntry = "";
                currEntryContainedQuote = false;

                // Line ended
                ProcessLineFromCSV(currLineEntries, currLineIndex, currentDataType);
                currLineIndex++;
                currLineEntries = new List<string>();

                linesSinceUpdate++;
                if(linesSinceUpdate > kLinesBetweenUpdate) {
                    linesSinceUpdate = 0;
                }
            } else {
                if(data[currCharIndex] == '"') {
                    inQuote = !inQuote;
                    currEntryContainedQuote = true;
                }

                // Entry level stuff
                if(data[currCharIndex] == ',') {
                    if(inQuote) {
                        currEntry += data[currCharIndex];
                    } else {
                        // If we were in a quote, trim bordering quotation marks
                        if(currEntryContainedQuote) {
                            currEntry = currEntry.Substring(1, currEntry.Length - 2);
                        }

                        currLineEntries.Add(currEntry);
                        currEntry = "";
                        currEntryContainedQuote = false;
                    }
                } else {
                    currEntry += data[currCharIndex];
                }

                currCharIndex++;
            }

            progress = (int)((float)currCharIndex / data.Length * 100.0f);
        }
        loadComplete = true;
        onCompleted(null);
    }

    private void ProcessLineFromCSV(List<string> currLineElements, int currLineIndex, DataType dataType) {
        if(currLineIndex != 0) {
            if(dataType == DataType.ColorIndexData) {
                string currentCountyRegion = currLineElements[0];
                List<int> lines = new List<int>();
                for(int columnIndex = 1; columnIndex < currLineElements.Count; columnIndex++) {
                    Assert.IsTrue((columnIndex != 0 || currentCountyRegion == "Afghanistan"), "First column first row was:" + currentCountyRegion);
                    lines.Add(int.Parse(currLineElements[columnIndex]));
                }

                AnimationCurve curve = new AnimationCurve();

                // Populate the curve with points from the list of integers
                int lastValue = 0;
                int lastValueLoaction = 0;
                for(int i = 0; i < lines.Count; i++) {
                    if(lastValue != lines[i] || i == 0 || i == lines.Count - 1) {
                        Keyframe key;
                        if(i != 0 && i != lines.Count - 1) {
                            key = new Keyframe(i - 1, (lastValue - 1) / amountOfColors);

                            curve.AddKey(key);
                        }
                        key = new Keyframe(i, (lines[i] - 1) / amountOfColors);


                        curve.AddKey(key);
                        lastValueLoaction = i;
                        lastValue = lines[i];
                    }
                }
                currentEddit.animationCurves.Add(curve);
                Debug.Log(currentCountyRegion.ToLower());
                currentEddit.countryRegionName.Add(currentCountyRegion.ToLower());
                currentEddit.SetDirty();
            } else {
                string currentCountyRegion = currLineElements[0];
                List<string> lines = new List<string>();
                for(int columnIndex = 1; columnIndex < currLineElements.Count; columnIndex++) {
                    Assert.IsTrue((columnIndex != 0 || currentCountyRegion == "Afghanistan"), "First column first row was:" + currentCountyRegion);
                    switch(columnIndex) {

                        case (int)KindOfInfo.Plug:
                        currentEdditCountryInfo.plugInfo.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.Currency:
                        currentEdditCountryInfo.currency.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.Voltage:
                        currentEdditCountryInfo.VoltageInfo.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.Continent:
                        currentEdditCountryInfo.continentInfo.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.Regions:
                        currentEdditCountryInfo.countryRegions.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.RegionsDescription:
                        currentEdditCountryInfo.regionDiscription.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.ATMInformation:
                        currentEdditCountryInfo.atmInformation.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.CurrencyIcon:
                        currentEdditCountryInfo.currencySymbol.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.TheBad:
                        currentEdditCountryInfo.TheBad.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.TheGood:
                        currentEdditCountryInfo.TheGood.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.TheUgly:
                        currentEdditCountryInfo.TheUgly.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.TransportInfo:
                        currentEdditCountryInfo.TransportInfo.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.TransportLink:
                        currentEdditCountryInfo.TransportLink.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.SimcardInfo:
                        currentEdditCountryInfo.SimcardInfo.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.SimcardCompanies:
                        currentEdditCountryInfo.SimcardCompanies.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.CurrencyInfo:
                        currentEdditCountryInfo.currencyInfo.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.NationalDish:
                        currentEdditCountryInfo.nationalDish.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.EventsAndHolidays:
                        currentEdditCountryInfo.eventsAndHolidays.Add(currLineElements[columnIndex]);
                        break;

                        // to config
                        /*case (int)KindOfInfo.Heathcare:
                        currentEdditCountryInfo.currencyInfo.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.Clothing:
                        currentEdditCountryInfo.currencyInfo.Add(currLineElements[columnIndex]);
                        break;
                        case (int)KindOfInfo.localCuisine:
                        currentEdditCountryInfo.currencyInfo.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.TapWater:
                        currentEdditCountryInfo.currencyInfo.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.TaxiAndFoodApps:
                        currentEdditCountryInfo.currencyInfo.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.TippingCulture:
                        currentEdditCountryInfo.currencyInfo.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.SoloFemaleTraveler:
                        currentEdditCountryInfo.currencyInfo.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.DrivingInformation:
                        currentEdditCountryInfo.currencyInfo.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.Commonscams:
                        currentEdditCountryInfo.nationalDish.Add(currLineElements[columnIndex]);
                        break;*/
                    }
                }
                currentEdditCountryInfo.countryRegionName.Add(currentCountyRegion.ToLower());
                currentEdditCountryInfo.SetDirty();
            }
        }
    }
}