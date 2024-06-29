using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class InfoPanel : MonoBehaviour, IPointerDownHandler, IDragHandler {
    private DateManager dateManager;
    private GUIManager guiManager;

    public RectTransform panelRectTransform;
    private RectTransform canvasRectTransform;
    public TextMeshProUGUI MapName;
    public float topPanelRectPadding = 40f;
    public float topInteractionPadding = 200f;
    public float canvasHeight;
    public RectTransform upperPannel;

    private Vector2 originalLocalPointerPosition;
    public Vector2 originalPanelLocalPosition;

    public float topPadding;
    public float bottomPadding;
    public float collapseToBottom = 200;

    private float dragSpeed = 10f;
    private ScrollRect myScrollRect;
    private Vector2 previousScrollPosition;
    private RectTransform myScrollRectTransform;
    public float bottomOffsetPercentage = 0.3f;
    public float panelHeightPercent = 0.8f;

    void Awake() {
        dateManager = DateManager.Instance;
        guiManager = GUIManager.Instance;
    }

    void Start() {
        panelRectTransform = GetComponent<RectTransform>();
        guiManager.mainCanvas = GetComponentInParent<Canvas>();
        canvasRectTransform = guiManager.mainCanvas.GetComponent<RectTransform>();

        myScrollRect = GetComponentInChildren<ScrollRect>();
        GetComponentInChildren<RectMask2D>().enabled = true;

        canvasHeight = canvasRectTransform.rect.height;
        Debug.Log("Height" + Screen.height);

        bottomPadding = (-upperPannel.rect.height / 2) + bottomPadding;
        topPadding = (upperPannel.rect.height / 2) - topPadding;

        Vector2 sizeDelta = panelRectTransform.sizeDelta;
        sizeDelta.y = canvasHeight * panelHeightPercent;
        panelRectTransform.sizeDelta = sizeDelta;

        dateManager.eneblePanel += EneblePanel;
        dateManager.disablePanel += DisablePanel;
        gameObject.SetActive(false);

        guiManager.screenRange.y = topInteractionPadding;

        panelRectTransform.localPosition = new Vector2(originalPanelLocalPosition.x, bottomPadding);

        dateManager.resetScrollRect += ScrollRectResetLayout;
        dateManager.rebuildScrollRect += ScrollRectRebuildLayout;
    }

    private void ScrollRectResetLayout() {
        LayoutRebuilder.ForceRebuildLayoutImmediate(myScrollRect.content);
        myScrollRect.normalizedPosition = new Vector2(0, 1);
        myScrollRect.velocity = new Vector2(-10, 0);
    }

    private void ScrollRectRebuildLayout() {
        LayoutRebuilder.ForceRebuildLayoutImmediate(myScrollRect.content);
    }

    IEnumerator ScrollRectRebuildLayoutCoroutine(bool resetScroll) {
        myScrollRect.velocity = new Vector2(0, 0);

        LayoutRebuilder.ForceRebuildLayoutImmediate(myScrollRect.content);

        yield return new WaitForEndOfFrame();
        myScrollRect.velocity = new Vector2(0, 0);

        LayoutRebuilder.ForceRebuildLayoutImmediate(myScrollRect.content);
    }

    private void ReAlignScrollRectLayout() {
        previousScrollPosition = myScrollRect.normalizedPosition;
        StartCoroutine(ScrollRectRebuildLayoutCoroutine(false));
        myScrollRect.normalizedPosition = previousScrollPosition;
    }


    public void EneblePanel() {
            gameObject.SetActive(true);
    }

    public void DisablePanel() {
        GUIManager.Instance.ResetScreenRangeX();
        GUIManager.Instance.screenRange.y = topInteractionPadding;

        gameObject.SetActive(false);
    }

    CountryInfoData liveCountryInfoData;
    string countryRegionName;

    int countryInfoDataIndex;
    int regionInfoDataIndex;
    int CheckString(string inputString) => string.IsNullOrEmpty(inputString) ? countryInfoDataIndex : regionInfoDataIndex;

    int startCountryIndex;

    private void StartFillData() {
        countryRegionName = dateManager.currentlySelectedCountry.name;
        liveCountryInfoData = dateManager.liveCountryInfoData;
        countryInfoDataIndex = liveCountryInfoData.GetCountryRegionIndex(countryRegionName);
    }

    public void OnPointerDown(PointerEventData eventData) {
        if(!PlayerControllerManager.Instance.IsDragging) {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRectTransform, eventData.position, eventData.pressEventCamera, out originalLocalPointerPosition);
            originalPanelLocalPosition = panelRectTransform.localPosition;
            GUIManager.Instance.screenRange.x = panelRectTransform.localPosition.y + topPanelRectPadding;
        }
    }

    public void ColapsePanel() {
        if(panelRectTransform.localPosition.y > bottomPadding + collapseToBottom) {
            panelRectTransform.localPosition = new Vector2(originalPanelLocalPosition.x, bottomPadding);
        } else {
            panelRectTransform.localPosition = new Vector2(originalPanelLocalPosition.x, topPadding);
        }
        guiManager.screenRange.x = panelRectTransform.localPosition.y + topPanelRectPadding;
    }

    public void PanelToggle() {
        if(panelRectTransform.localPosition.y > bottomPadding + collapseToBottom) {
            ClosePanel();
        } else {
            OpenPanel();
        }
    }

    public void OpenPanel() {
        panelRectTransform.localPosition = new Vector2(originalPanelLocalPosition.x, topPadding);
        guiManager.screenRange.x = panelRectTransform.localPosition.y + topPanelRectPadding;
    }

    public void ClosePanel() {
        panelRectTransform.localPosition = new Vector2(originalPanelLocalPosition.x, bottomPadding);
        guiManager.screenRange.x = panelRectTransform.localPosition.y + topPanelRectPadding;
    }


    public void OnDrag(PointerEventData eventData) {
        if(!PlayerControllerManager.Instance.IsDragging) { return; }


        Vector2 localPointerPosition;
        if(RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRectTransform, eventData.position, eventData.pressEventCamera, out localPointerPosition)) {

            // Calculate the new y position
            float newY = originalPanelLocalPosition.y + (localPointerPosition.y - originalLocalPointerPosition.y);

            // Clamp the new y position to stay within the bottom limit
            float newYClamped = Mathf.Clamp(newY, bottomPadding, topPadding);

            // Set the new local position with smoothing
            float smoothY = Mathf.Lerp(panelRectTransform.localPosition.y, newYClamped, dragSpeed * Time.deltaTime);
            panelRectTransform.localPosition = new Vector2(originalPanelLocalPosition.x, smoothY);
            guiManager.screenRange.x = panelRectTransform.localPosition.y + topPanelRectPadding;
        }
    }

    private bool coroutineRunning = false;
    public void ScrollRectOnChange() {
        if(Mathf.Abs(myScrollRect.velocity.y) > 0.1f && myScrollRect.verticalNormalizedPosition <= 0) {
            if(coroutineRunning == false) {
                StartCoroutine(ScrollCoroutine());
            }
        }
    }

    IEnumerator ScrollCoroutine() {
        coroutineRunning = true;

        while(panelRectTransform.localPosition.y < topPadding - 0.1) {
            float smoothY = Mathf.Lerp(panelRectTransform.localPosition.y, topPadding, dragSpeed * Time.deltaTime);
            panelRectTransform.localPosition = new Vector2(originalPanelLocalPosition.x, smoothY);
            GUIManager.Instance.screenRange.x = panelRectTransform.localPosition.y + topPadding;

            yield return null;
        }

        coroutineRunning = false;
    }
}