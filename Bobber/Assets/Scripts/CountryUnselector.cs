using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CountryUnselector : MonoBehaviour {
    private void OnMouseUp() {
        if(!PlayerControllerManager.Instance.NoGlobeAction && !PlayerControllerManager.Instance.IsDragging) {
            DateManager.Instance.currentlySelectedCountry = null;
        }
    }
}
