using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PanelCloser : MonoBehaviour
{
    RectTransform myRect;
    public InfoPanel myInfoPanel;

    void Start() {
        myRect = GetComponent<RectTransform>();
    }

    void Update()
    {
        if(myInfoPanel.panelRectTransform.localPosition.y > myInfoPanel.bottomPadding + myInfoPanel.collapseToBottom) {
            myRect.localEulerAngles = Vector3.zero;
        } else {
            myRect.localEulerAngles = new Vector3(0,0,180);
        }
    }
}
