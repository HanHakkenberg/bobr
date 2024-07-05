using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ColorTextSetter : MonoBehaviour
{
    public TextMeshProUGUI[] explainText;

    void OnEnable()
    {
        for(int i = 0; i < DateManager.Instance._currentData.colorInfo.Length; i++) {
            explainText[i].text = DateManager.Instance._currentData.colorInfo[i].collorInfo;
        }
    }
}
