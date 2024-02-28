using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Dragger : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler {
    private RectTransform panelRectTransform;
    private RectTransform canvasRectTransform;

    private bool isDragging = false;
    private Vector2 originalLocalPointerPosition;
    private Vector2 originalPanelLocalPosition;

    private float topPadding;
    public float bottomPadding;

    [SerializeField] private float dragSpeed = 10f;
    public ScrollRect myScrollRect;

    void Start() {
        panelRectTransform = GetComponent<RectTransform>();
        canvasRectTransform = GetComponentInParent<Canvas>().GetComponent<RectTransform>();

        // Calculate the bottom limit position (30% of the screen height from the bottom)
        Vector2 sizeDelta = panelRectTransform.sizeDelta;
        sizeDelta.y = canvasRectTransform.rect.height * 0.8f;
        panelRectTransform.sizeDelta = sizeDelta;
        topPadding = canvasRectTransform.rect.height * 0.3f;
        bottomPadding = -canvasRectTransform.rect.height * 0.42f;
    }

    public void OnPointerDown(PointerEventData eventData) {
        if(!isDragging) {
            isDragging = true;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRectTransform, eventData.position, eventData.pressEventCamera, out originalLocalPointerPosition);
            originalPanelLocalPosition = panelRectTransform.localPosition;
        }
    }

    public void OnDrag(PointerEventData eventData) {
        if(!isDragging)
            return;

        Vector2 localPointerPosition;
        if(RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRectTransform, eventData.position, eventData.pressEventCamera, out localPointerPosition)) {
            // Calculate the new y position
            float newY = originalPanelLocalPosition.y + (localPointerPosition.y - originalLocalPointerPosition.y);

            // Clamp the new y position to stay within the bottom limit
            float newYClamped = Mathf.Clamp(newY, bottomPadding, topPadding);
            if(newYClamped >= topPadding * 0.99f) {
                myScrollRect.enabled = true;
                Debug.Log("Test");
            } else {
                myScrollRect.enabled = false;
            }

            // Set the new local position with smoothing
            float smoothY = Mathf.Lerp(panelRectTransform.localPosition.y, newYClamped, dragSpeed * Time.deltaTime);
            panelRectTransform.localPosition = new Vector2(originalPanelLocalPosition.x, smoothY);
        }
    }

    public void StopScroll() {
        if(myScrollRect.normalizedPosition.y >= 1f) {
            myScrollRect.normalizedPosition = new Vector2(myScrollRect.normalizedPosition.x,0.99f);
            myScrollRect.enabled = false;
        }
    }


    public void OnPointerUp(PointerEventData eventData) {
        if(isDragging)
            isDragging = false;
    }
}
