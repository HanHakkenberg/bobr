using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ColorTextSetter : MonoBehaviour {
    public TextMeshProUGUI[] explainText;

    void Start() {
        DateManager.Instance.mapChanged += CheckText;
        CheckText();
    }

    void CheckText() {
        for(int i = 0; i < explainText.Length; i++) {
            if(DateManager.Instance._currentData.colorInfo.Length > i) {
                explainText[i].gameObject.SetActive(true);
                explainText[i].text = DateManager.Instance._currentData.colorInfo[i].collorInfo;
            } else {
                explainText[i].gameObject.SetActive(false);
            }
        }
    }
}
