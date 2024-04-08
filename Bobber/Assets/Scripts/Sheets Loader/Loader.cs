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

    int[] monthSteps = new int[] {
    0, 15, 23, 31,
    31, 38, 45, 60,
    60, 68, 76, 91,
    91, 99, 106, 121,
    121, 129, 137, 152,
    152, 160, 168, 182,
    182, 189, 196, 213,
    213, 221, 229, 244,
    244, 252, 260, 274,
    274, 282, 290, 305,
    305, 313, 321, 335,
    335, 343, 351, 366
};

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



    public void AfterDownload(string data) {
        if(null == data) {
            Debug.LogError("Was not able to download data or retrieve stale data.");
            // TODO: Display a notification that this is likely due to poor internet connectivity
            //       Maybe ask them about if they want to report a bug over this, though if there's no internet I guess they can't
        } else {
            StartCoroutine(ProcessData(data, AfterProcessData));
        }
    }

    public void LoadColorIndexDataInstantly(string key, ColorIndexData currentColorIndexData) {
        currentDataType = DataType.ColorIndexData;
        currentEddit = currentColorIndexData;
        currentEddit.myKey = key;
        currentEddit.countryRegionName.Clear();
        currentEddit.animationCurves.Clear();
        CSVDownloader.InstantDownloadData(InstantAfterDownload, key);
        currentEddit.SetDirty();
    }

    public void LoadColorIndexData(string key, ColorIndexData _currentCountryInfoData) {
        currentDataType = DataType.ColorIndexData;
        currentEddit = _currentCountryInfoData;
        currentEddit.myKey = key;
        StartCoroutine(CSVDownloader.DownloadData(InstantAfterDownload, key));
    }

    public void LoadCountryInfoData(string key, CountryInfoData _currentCountryInfoData) {
        currentDataType = DataType.CountryInfoData;
        currentEdditCountryInfo = _currentCountryInfoData;
        StartCoroutine(CSVDownloader.DownloadData(InstantAfterDownload, key));
    }

    public void LoadCountryInfoDataInstantly(string key, CountryInfoData _currentCountryInfoData) {
        currentDataType = DataType.CountryInfoData;
        currentEdditCountryInfo = _currentCountryInfoData;
        _currentCountryInfoData.mykey = key;
        currentEdditCountryInfo.countryRegionName.Clear();
        CSVDownloader.InstantDownloadData(InstantAfterDownload, key);
        currentEdditCountryInfo.SetDirty();
    }


    public void InstantAfterDownload(string data) {
        if(null == data) {
            Debug.LogError("Was not able to download data or retrieve stale data.");
            // TODO: Display a notification that this is likely due to poor internet connectivity
            //       Maybe ask them about if they want to report a bug over this, though if there's no internet I guess they can't
        } else {
            if(Application.isPlaying) {
                StartCoroutine(StartProcessData(data, AfterProcessData));
            } else {
                ProcessDataInstantly(data, AfterProcessData);
            }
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
        char lineEnding = Utils.NewLineCharacter();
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

    public IEnumerator StartProcessData(string data, System.Action<string> onCompleted) {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        ProcessDataInstantly(data, onCompleted);
    }

    public IEnumerator WaitFrame() {
        yield return new WaitForEndOfFrame();
    }

    public void ProcessDataInstantly(string data, System.Action<string> onCompleted) {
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
        char lineEnding = Utils.NewLineCharacter();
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
                    if(Application.isPlaying) {
                        StartCoroutine(WaitFrame());
                        IEnumerator waitFor = WaitFrame();
                        while(waitFor.MoveNext()) { }
                    }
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
                if(currLineElements.Count <= 3) {
                    string currentCountyRegion = currLineElements[0];
                    float line = float.Parse(currLineElements[1]);

                    AnimationCurve curve = new AnimationCurve();

                    Keyframe key;
                    key = new Keyframe(0, line);
                    curve.AddKey(key);
                    key = new Keyframe(366, line);
                    curve.AddKey(key);

                    currentEddit.reasoning.Add(currLineElements[currLineElements.Count - 1]);

                    currentEddit.animationCurves.Add(curve);
                    currentEddit.countryRegionName.Add(currentCountyRegion.ToLower());
                    currentEddit.SetDirty();
                } else {
                    string currentCountyRegion = currLineElements[0];
                    List<float> lines = new List<float>();
                    for(int columnIndex = 1; columnIndex < currLineElements.Count - 1; columnIndex++) {
                        lines.Add(float.Parse(currLineElements[columnIndex]));
                    }

                    currentEddit.reasoning.Add(currLineElements[currLineElements.Count - 1]);

                    AnimationCurve curve = new AnimationCurve();

                    // Populate the curve with points from the list of integers
                    float lastValue = 0;
                    for(int i = 0; i < lines.Count; i++) {
                        if(lastValue != lines[i] || i == 0 || i == lines.Count - 1) {
                            Keyframe key;
                            if(i != 0 && i != lines.Count - 1 || i != 0 && i == lines.Count - 1 && lastValue != lines[i]) {
                                key = new Keyframe(monthSteps[i] - 1, lastValue);
                                curve.AddKey(key);
                            }
                            key = new Keyframe(monthSteps[i], lines[i]);


                            curve.AddKey(key);
                            lastValue = lines[i];
                        }
                    }
                    currentEddit.animationCurves.Add(curve);
                    currentEddit.countryRegionName.Add(currentCountyRegion.ToLower());
                    currentEddit.SetDirty();
                }
            } else {
                string currentCountyRegion = currLineElements[0];
                List<string> lines = new List<string>();
                for(int columnIndex = 1; columnIndex < currLineElements.Count; columnIndex++) {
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
                        string newATMString = currLineElements[columnIndex];
                        newATMString = newATMString.Replace(Utils.NewLineString(), "");
                        currentEdditCountryInfo.atmInformation.Add(newATMString);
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
                        currentEdditCountryInfo.transportInfo.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.TransportLink:
                        currentEdditCountryInfo.transportLink.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.SimcardInfo:
                        currentEdditCountryInfo.simcardInfo.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.SimcardCompanies:
                        currentEdditCountryInfo.simcardCompanies.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.CurrencyInfo:
                        currentEdditCountryInfo.currencyInfo.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.NationalDish:
                        currentEdditCountryInfo.nationalDish.Add(currLineElements[columnIndex]);
                        break;

                        case (int)KindOfInfo.EventsAndHolidays:
                        string newEventString = currLineElements[columnIndex];
                        newEventString = newEventString.Replace(Utils.NewLineString(), "");
                        currentEdditCountryInfo.eventsAndHolidays.Add(newEventString);
                        break;

                        case (int)KindOfInfo.Commonscams:
                        currentEdditCountryInfo.commonScams.Add(currLineElements[columnIndex]);
                        break;
                        
                        case (int)KindOfInfo.DrivingInformation:
                        currentEdditCountryInfo.carAndRentalInfo.Add(currLineElements[columnIndex]);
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

*/
                    }
                }
                currentEdditCountryInfo.countryRegionName.Add(currentCountyRegion.ToLower());
                currentEdditCountryInfo.SetDirty();
            }
        }
    }
}