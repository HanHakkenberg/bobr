using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CountrySelector : MonoBehaviour {
    public void SelectCountry() {
        DateManager.Instance.currentlySelectedCountry = transform.parent.gameObject;
    }

    private void OnMouseUp() {
        if(!PlayerControllerManager.Instance.MouseOverUI && !PlayerControllerManager.Instance.IsDragging) {
            SelectCountry();
        }
    }
}
