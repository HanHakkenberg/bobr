using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CountrySelector : MonoBehaviour {
    public bool useParent;

    public void SelectCountry() {
        if(useParent) {
            DateManager.Instance.currentlySelectedCountry = transform.parent.gameObject;
        } else {
        DateManager.Instance.currentlySelectedCountry = gameObject;
        }
    }

    private void OnMouseUp() {
        if(!PlayerControllerManager.Instance.MouseOverUI && !PlayerControllerManager.Instance.IsDragging) {
            SelectCountry();
        }
    }
}
