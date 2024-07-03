using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenSettings : MonoBehaviour {
    public void OpenNow() {
        DateManager.Instance.eneblePanel.Invoke(1);
    }
}
