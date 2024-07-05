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
    private Vector2 previousScrollPosition;
    public float bottomOffsetPercentage = 0.3f;
    public float panelHeightPercent = 0.8f;

    public GameObject[] panels;
    public ScrollRect[] scrollRects;
    int currentPanel;

    void Awake() {
        dateManager = DateManager.Instance;
        guiManager = GUIManager.Instance;
    }

    void Start() {
        panelRectTransform = GetComponent<RectTransform>();
        guiManager.mainCanvas = GetComponentInParent<Canvas>();
        canvasRectTransform = guiManager.mainCanvas.GetComponent<RectTransform>();

        scrollRects = new ScrollRect[panels.Length];
        for(int i = 0; i < panels.Length; i++) {
            scrollRects[i] = panels[i].GetComponentInChildren<ScrollRect>();
        }

        GetComponentInChildren<RectMask2D>().enabled = true;

        canvasHeight = canvasRectTransform.rect.height;

        bottomPadding = (-upperPannel.rect.height / 2) + bottomPadding;
        topPadding = panelRectTransform.localPosition.y;

        dateManager.eneblePanel += EneblePanel;
        dateManager.disablePanel += DisablePanel;
        gameObject.SetActive(false);
        CloseAllPanels();

        guiManager.screenRange.y = topInteractionPadding;

        panelRectTransform.localPosition = new Vector2(originalPanelLocalPosition.x, bottomPadding);

        dateManager.resetScrollRect += ScrollRectResetLayout;
        dateManager.rebuildScrollRect += ScrollRectRebuildLayout;
    }

    public void CloseAllPanels() {
        for(int i = 0; i < panels.Length; i++) {
            panels[i].gameObject.SetActive(false);
        }
    }

    private void ScrollRectResetLayout() {
        LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRects[currentPanel].content);
        //myScrollRect.normalizedPosition = new Vector2(0, 1);
        scrollRects[currentPanel].velocity = new Vector2(0, -200000);
    }

    private void ScrollRectRebuildLayout() {
        LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRects[currentPanel].content);
    }


    /*    IEnumerator ScrollRectRebuildLayoutCoroutine(bool resetScroll) {
            scrollRects[currentPanel].velocity = new Vector2(0, -200000);


            LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRects[currentPanel].content);

            yield return new WaitForEndOfFrame();
            scrollRects[currentPanel].velocity = new Vector2(0, -200000);
        
            LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRects[currentPanel].content);
        }

        private void ReAlignScrollRectLayout() {
            previousScrollPosition = scrollRects[currentPanel].normalizedPosition;
            StartCoroutine(ScrollRectRebuildLayoutCoroutine(false));
            scrollRects[currentPanel].normalizedPosition = previousScrollPosition;
        }*/


    public void EneblePanel(int panel) {

        if(gameObject.activeSelf == false || gameObject.activeSelf == true && currentPanel != panel) {

            if(panelRectTransform.localPosition.y < topPadding / 2) {
                panelRectTransform.localPosition = new Vector2(originalPanelLocalPosition.x, topPadding / 2);
            }

            currentPanel = panel;
            CloseAllPanels();
            gameObject.SetActive(true);
            panels[panel].gameObject.SetActive(true);
        }

        scrollRects[currentPanel].velocity = new Vector2(0, -200000);
    }

    public void DisablePanel() {
        GUIManager.Instance.ResetScreenRangeX();
        GUIManager.Instance.screenRange.y = topInteractionPadding;
        CloseAllPanels();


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
        if(Mathf.Abs(scrollRects[currentPanel].velocity.y) > 0.1f && scrollRects[currentPanel].verticalNormalizedPosition <= 0) {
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