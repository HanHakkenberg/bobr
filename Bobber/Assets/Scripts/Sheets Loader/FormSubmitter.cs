using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class FormSubmitter : MonoBehaviour {
    [SerializeField] TMP_Dropdown[] dropDowns;
    [SerializeField] TextMeshProUGUI inputCountryField;
    [SerializeField] TextMeshProUGUI inputField;


    string URL = "https://docs.google.com/forms/u/0/d/e/1FAIpQLSdpqhPHIhOL0Ls8nB43-iChwiDVpfQITjop8lAW8Ha4-dCu_Q/formResponse";


    public void Send() {
        string toSubmit = "---------------------------\n\n";
        for (int i = 0; i < dropDowns.Length; i++) {
            if(dropDowns[i].enabled == true) {
                toSubmit += dropDowns[i].captionText.text + "\n\n";
            }
        }

        toSubmit += "\n" + inputCountryField.text + "\n\n" + inputField.text;
        StartCoroutine(Post(toSubmit));
    }

    IEnumerator Post(string s1) {
        WWWForm form = new WWWForm();
        form.AddField("entry.1863789594", s1);




        UnityWebRequest www = UnityWebRequest.Post(URL, form);

        yield return www.SendWebRequest();

    }
}
