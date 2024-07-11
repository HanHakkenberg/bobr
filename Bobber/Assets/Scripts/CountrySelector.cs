using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CountrySelector : MonoBehaviour {
    public bool useParent;
    private bool isMouseDown = false;

    public void SelectCountry() {
        if(useParent) {
            DateManager.Instance.currentlySelectedCountry = transform.parent.gameObject;
        } else {
            DateManager.Instance.currentlySelectedCountry = gameObject;
        }
    }

    private void OnMouseUp() {
        if(!PlayerControllerManager.Instance.MouseOverUI && !PlayerControllerManager.Instance.IsDragging) {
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

    private float delay = 0.18f;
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
        SelectCountry();
    }
}
