using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CountrySelector : MonoBehaviour {
    public void SelectCountry() {
        DateManager.Instance.currentlySelectedCountry = transform.parent.gameObject;
    }

    private void OnMouseDown() {
        if(!PlayerControllerManager.Instance.NoGlobeAction && !PlayerControllerManager.Instance.IsDragging) {
            SelectCountry();
        }
    }
}
