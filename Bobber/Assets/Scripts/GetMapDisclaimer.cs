using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GetMapDisclaimer : MonoBehaviour
{

    TextMeshProUGUI myTextHolder;
    void Awake ()
    {
        myTextHolder = GetComponent<TextMeshProUGUI>();
        DateManager.Instance.mapChanged += loadDisclaimer;
        loadDisclaimer();
    }

    public void loadDisclaimer() {
        Debug.Log("L");
        myTextHolder.text = DateManager.Instance.liveData[DateManager.Instance._currentDataIndex].mapDisclaimer;
    }
}
