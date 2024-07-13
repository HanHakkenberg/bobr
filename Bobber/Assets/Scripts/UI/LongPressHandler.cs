using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using UnityEngine.UI;

public class LongPressHandler : MonoBehaviour, IPointerDownHandler, IPointerUpHandler {
    public float longPressDuration = 1.0f; // Duration in seconds for long press
    private float pressedTime = 0.0f;
    private Coroutine longPressCoroutine;

    public RectTransform hiderObject;
    public RectTransform hiddenObject;

    public void OnPointerDown(PointerEventData eventData) {
        pressedTime = Time.time;
        // Start the coroutine to detect a long press
        longPressCoroutine = StartCoroutine(LongPressDetection());
    }

    public void OnPointerUp(PointerEventData eventData) {
        // Stop the coroutine when the pointer is released
        if(longPressCoroutine != null)
            StopCoroutine(longPressCoroutine);

        float pressDuration = Time.time - pressedTime;
        if(pressDuration >= longPressDuration) {
            hiderObject.gameObject.SetActive(false);
            hiddenObject.gameObject.SetActive(true);
        }
    }

    IEnumerator LongPressDetection() {
        while(true) {
            float pressDuration = Time.time - pressedTime;
            if(pressDuration >= longPressDuration) {
                // Perform the action for a long press
                hiderObject.gameObject.SetActive(false);
                hiddenObject.gameObject.SetActive(true);
                LayoutRebuilder.MarkLayoutForRebuild(hiderObject);
                DateManager.Instance.rebuildScrollRect();
                yield break;
            }
            yield return null;
        }
    }

    private void OnEnable() {
        hiderObject.gameObject.SetActive(true);
        hiddenObject.gameObject.SetActive(false);
    }
}