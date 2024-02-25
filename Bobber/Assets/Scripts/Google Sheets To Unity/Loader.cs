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
    private float amountOfColors;

    public void Load() {
        StartCoroutine(CSVDownloader.DownloadData(AfterDownload));
    }
    public void AfterDownload(string data) {
        if(null == data) {
            Debug.LogError("Was not able to download data or retrieve stale data.");
            // TODO: Display a notification that this is likely due to poor internet connectivity
            //       Maybe ask them about if they want to report a bug over this, though if there's no internet I guess they can't
        } else {
            StartCoroutine(ProcessData(data, AfterProcessData));
        }
    }

    public void LoadInstantly(string key, ColorIndexData currentColorIndexData) {
        currentEddit = currentColorIndexData;
        currentEddit.countryRegionName.Clear();
        currentEddit.animationCurves.Clear();
        CSVDownloader.InstantDownloadData(InstantAfterDownload, key);
        EditorUtility.SetDirty(currentEddit);
    }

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
            EditorUtility.SetDirty(currentEddit);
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
                ProcessLineFromCSV(currLineEntries, currLineIndex);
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
                ProcessLineFromCSV(currLineEntries, currLineIndex);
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

    private void ProcessLineFromCSV(List<string> currLineElements, int currLineIndex) {

        if(currLineIndex != 0) {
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
                    Keyframe key = new Keyframe(i, (lines[i] - 1) / amountOfColors);
                    key.inTangent = 0;
                    key.outTangent = 0;


                    curve.AddKey(key);
                    lastValueLoaction = i;
                    lastValue = lines[i];
                }
            }

            for(int i = 0; i < curve.length; i++) {
                AnimationUtility.SetKeyBroken(curve, i, true);
                AnimationUtility.SetKeyLeftTangentMode(curve, i, AnimationUtility.TangentMode.Constant);
                AnimationUtility.SetKeyRightTangentMode(curve, i, AnimationUtility.TangentMode.Constant);
            }

            currentEddit.animationCurves.Add(curve);
            Debug.Log(currentCountyRegion.ToLower());
            currentEddit.countryRegionName.Add(currentCountyRegion.ToLower());
            currentEddit.SetDirty();
        }
    }
}