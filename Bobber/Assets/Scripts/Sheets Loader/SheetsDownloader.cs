using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// CSVDownloader.cs
using UnityEngine.Networking;

public static class SheetsDownloader {
    private const string urlStart = "https://docs.google.com/spreadsheets/d/";
    private const string urlEnd = "/export?format=csv";

    internal static IEnumerator DownloadData(System.Action<string> onCompleted, string key) {
        yield return new WaitForEndOfFrame();

        string downloadedData = null;
        using(UnityWebRequest webRequest = UnityWebRequest.Get(urlStart + key + urlEnd)) {
            //Debug.Log("Start Downloading");
            yield return webRequest.SendWebRequest();
            int errorInterger = ExtractEqualsIndex(webRequest.downloadHandler);
            if(webRequest.isNetworkError || (-1 == errorInterger)) {
                Debug.Log("Download Error: " + webRequest.error);
            } else {
                downloadedData = webRequest.downloadHandler.text.Substring(errorInterger + 1);
            }
        }

        onCompleted(downloadedData);
    }

    internal static void InstantDownloadData(System.Action<string> onCompleted, string key) {
        string downloadedData = null;
        using(UnityWebRequest webRequest = UnityWebRequest.Get(urlStart + key + urlEnd)) {
            //Debug.Log("Start Downloading");
            webRequest.SendWebRequest();

            while(!webRequest.isDone) {
            }
            if(webRequest.isNetworkError || webRequest.isHttpError) {
                Debug.Log("Download Error: " + webRequest.error);
            } else {
                int equalsIndex = ExtractEqualsIndex(webRequest.downloadHandler);
                if(equalsIndex == -1) {
                    Debug.Log("Download Error: Invalid format");
                    return;
                } else {
                    downloadedData = webRequest.downloadHandler.text.Substring(equalsIndex + 1);
                }
            }
        }

        onCompleted(downloadedData);
    }


    private static int ExtractEqualsIndex(DownloadHandler d) {
        if(d.text == null || d.text.Length < 10) {
            return -1;
        }
        // First term will be preceeded by version number, e.g. "100=English"
        string versionSection = d.text.Substring(0, 5);
        int equalsIndex = versionSection.IndexOf('=');
        if(equalsIndex == -1)
            Debug.Log("Could not find a '=' at the start of the CVS");
        return equalsIndex;
    }
}