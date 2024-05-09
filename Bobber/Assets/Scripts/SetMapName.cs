using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SetMapName : MonoBehaviour
{
    TextMeshProUGUI myText;
    void Start()
    {
        myText = GetComponent<TextMeshProUGUI>();
        DateManager.Instance.mapChanged += SetName;
    }

    public void SetName()
    {
        myText.text = DateManager.Instance._currentData.mapName;
    }
}
