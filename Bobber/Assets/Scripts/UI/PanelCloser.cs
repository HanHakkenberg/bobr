using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PanelCloser : MonoBehaviour {
    public RectTransform myRect;
    public InfoPanel myInfoPanel;

    void Update() {
        if(myInfoPanel.panelRectTransform.localPosition.y > myInfoPanel.bottomPadding + myInfoPanel.collapseToBottom) {
            myRect.localEulerAngles = new Vector3(0, 0, 180);
        } else {
            myRect.localEulerAngles = Vector3.zero;
        }
    }

    public void OpenClosePanel() {
        myInfoPanel.PanelToggle();
    }
}
