using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CountrySelector : MonoBehaviour {
    public bool useParent;
    private bool isMouseDown = false;
    private CountrySelector parentSelector;
    private RegionNameHolder myRegionNameHolder;
    private float delay = 0.18f;

    private void Awake() {
        if(useParent == true) {
            parentSelector = transform.parent.GetComponent<CountrySelector>();
        }

        myRegionNameHolder = GetComponent<RegionNameHolder>();
    }

    public void SelectCountry() {
        if(useParent) {
            DateManager.Instance.currentlySelectedCountry = parentSelector;
        } else {
            DateManager.Instance.currentlySelectedCountry = this;
        }
    }
    private void OnMouseUp() {
        if(!PlayerControllerManager.Instance.MouseOverUI && !PlayerControllerManager.Instance.IsDragging && !PlayerControllerManager.Instance.isZooming) {
            if(!isMouseDown) {
                // First click
                isMouseDown = true;
                StartCoroutine(WaitForSecondClick());
            } else {
                // Reset flag immediately on second click anywhere
                isMouseDown = false;
            }
        }
    }

    IEnumerator WaitForSecondClick() {
        float endTime = Time.time + delay;

        while(Time.time < endTime) {
            if(Input.GetMouseButtonDown(0)) {
                // Second click happened within the delay
                yield break; // Exit coroutine
            }
            yield return null;
        }

        // No second click within the delay, execute SelectCountry()
        if(isMouseDown) {
            isMouseDown = false;
            SelectCountry();
        }
    }

    public void SelectCountryBorder() {
        myRegionNameHolder.SelectCountry();
    }

    public void DeSelectCountryBorder() {
        myRegionNameHolder.DeSelectCountry();
    }
}
