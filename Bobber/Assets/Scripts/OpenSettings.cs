using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenSettings : MonoBehaviour {
    [SerializeField] int toOpen;

    public void OpenNow() {
        DateManager.Instance.eneblePanel.Invoke(toOpen);
    }
}
