using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class FormSubmitter : MonoBehaviour {
    [SerializeField] TMP_Dropdown[] dropDowns;
    [SerializeField] TextMeshProUGUI inputCountryField;
    [SerializeField] TextMeshProUGUI inputField;
    [SerializeField] bool similateNoInternet;


    string URL = "https://docs.google.com/forms/u/0/d/e/1FAIpQLSdpqhPHIhOL0Ls8nB43-iChwiDVpfQITjop8lAW8Ha4-dCu_Q/formResponse";
    private const string PENDING_DATA_KEY = "PendingData";

    void Start() {
        if(PlayerPrefs.HasKey(PENDING_DATA_KEY)) {
            StartCoroutine(TryPostPendingData());
        }
    }

    public void PostData(string s1) {
        if(IsInternetAvailable()) {
            StartCoroutine(Post(s1));
        } else {
            SavePendingData(s1);
        }
    }

    private IEnumerator Post(string s1) {
        WWWForm form = new WWWForm();
        form.AddField("entry.1863789594", s1);

        UnityWebRequest www = UnityWebRequest.Post(URL, form);

        yield return www.SendWebRequest();

        if(www.result != UnityWebRequest.Result.Success) {
            SavePendingData(s1);
            Debug.Log("Error while sending data. Saving data locally.");
        } else {
            Debug.Log("Data sent successfully");
        }
    }

    private void SavePendingData(string data) {
        List<string> pendingData = GetPendingData();
        pendingData.Add(data);
        PlayerPrefs.SetString(PENDING_DATA_KEY, string.Join("|", pendingData.ToArray()));
        PlayerPrefs.Save();
        StartCoroutine(TryPostPendingData());
    }

    private List<string> GetPendingData() {
        string savedData = PlayerPrefs.GetString(PENDING_DATA_KEY, string.Empty);
        return new List<string>(savedData.Split(new char[] { '|' }, System.StringSplitOptions.RemoveEmptyEntries));
    }

    private IEnumerator TryPostPendingData() {
        while(true) {
            Debug.Log("Form Submitter error: No internet connection!");

            if(IsInternetAvailable()) {
                List<string> pendingData = GetPendingData();
                foreach(string data in pendingData) {
                    yield return StartCoroutine(Post(data));
                }
                PlayerPrefs.DeleteKey(PENDING_DATA_KEY);
                break;
            } else if(!PlayerPrefs.HasKey(PENDING_DATA_KEY)) {
                break;
            }

            yield return new WaitForSeconds(1);
        }
    }

    private bool IsInternetAvailable() {
        if(similateNoInternet == true) {
            return false;
        }

        return Application.internetReachability != NetworkReachability.NotReachable;
    }

    public void Send() {
        if(inputField.text == "") {
            return;
        }

        string toSubmit = "---------------------------\n\n";
        for(int i = 0; i < dropDowns.Length; i++) {
            if(dropDowns[i].value != 0) {
                toSubmit += "<" + dropDowns[i].captionText.text + ">\n\n\n";
            }
        }

        toSubmit += inputCountryField.text + "\n\n" + inputField.text;
        PostData(toSubmit);
    }
}
