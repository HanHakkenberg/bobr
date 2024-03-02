using UnityEngine;
using UnityEngine.EventSystems;

public class LongPressHandler : MonoBehaviour, IPointerDownHandler, IPointerUpHandler {
    public float longPressDuration = 1.0f; // Duration in seconds for long press
    private float pressedTime = 0.0f;
    public GameObject hiderObject;
    public GameObject hiddenObject;

    public void OnPointerDown(PointerEventData eventData) {
        pressedTime = Time.time;
    }

    public void OnPointerUp(PointerEventData eventData) {
        float pressDuration = Time.time - pressedTime;
        if(pressDuration >= longPressDuration) {
            hiderObject.SetActive(false);
            hiddenObject.SetActive(true);
        }
    }

    private void OnEnable() {
        hiderObject.SetActive(true);
        hiddenObject.SetActive(false);
    }
}