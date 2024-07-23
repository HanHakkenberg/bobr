using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CountryUnselector : MonoBehaviour {
    private void OnMouseUp() {
        if(!PlayerControllerManager.Instance.MouseOverUI && !PlayerControllerManager.Instance.IsDragging && !PlayerControllerManager.Instance.isZooming) {
            DateManager.Instance.currentlySelectedCountry = null;
        }
    }
}
