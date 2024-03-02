using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InfoPanel : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler {
    private RectTransform panelRectTransform;
    private RectTransform canvasRectTransform;
    private Canvas myCanvas;

    private bool isDragging = false;
    private Vector2 originalLocalPointerPosition;
    private Vector2 originalPanelLocalPosition;

    private float topPadding;
    private float bottomPadding;

    private float dragSpeed = 10f;
    private ScrollRect myScrollRect;

    [Header("Main Header")]
    public TextMeshProUGUI NameInfoHeather;

    [Header("Country Info")]
    public TextMeshProUGUI countryInfoHeather;
    public TextMeshProUGUI continentText;
    public TextMeshProUGUI infoText;
    public Image flagHolder;
    public ContinentColor[] continents;
    private string[] regions;

    [Header("Map Graph")]
    public TextMeshProUGUI dateText;

    [Header("Basic Info")]
    public TextMeshProUGUI currencyText;
    public TextMeshProUGUI currencyIconText;


    [Space(10)]
    public TextMeshProUGUI plugText;
    public Image[] plugsImages;
    public int plugStartSize = 150;

    int countryInfoDataIndex;

    [Header("Good Bad Ugly")]
    public TextMeshProUGUI theGoodText;
    public TextMeshProUGUI theBadText;
    public TextMeshProUGUI theUglyText;


    void Start() {
        panelRectTransform = GetComponent<RectTransform>();
        myCanvas = GetComponentInParent<Canvas>();
        canvasRectTransform = myCanvas.GetComponent<RectTransform>();
        myScrollRect = GetComponentInChildren<ScrollRect>(); ;


        Vector2 sizeDelta = panelRectTransform.sizeDelta;
        sizeDelta.y = canvasRectTransform.rect.height * 0.8f;
        panelRectTransform.sizeDelta = sizeDelta;
        topPadding = canvasRectTransform.rect.height * 0.3f;
        bottomPadding = -canvasRectTransform.rect.height * 0.42f;

        DateManager.Instance.selectedCountryChanged += SelectedCountryChange;
        gameObject.SetActive(false);
    }

    void Update() {
        Vector2 cursorPosition = Input.mousePosition;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(myCanvas.transform as RectTransform, cursorPosition, myCanvas.worldCamera, out Vector2 localCursorPos);

        if(localCursorPos.y > panelRectTransform.localPosition.y && !isDragging) {
            DateManager.Instance.canDeselect = true;
        } else {
            DateManager.Instance.canDeselect = false;
        }
    }

    void OnDisable() {
        DateManager.Instance.canDeselect = true;
    }

    Vector2 orginVolocity = new Vector2(0, 0);
    public void SelectedCountryChange() {
        if(DateManager.Instance.currentlySelectedCountry == null) {
            gameObject.SetActive(false);
            return;
        }

        gameObject.SetActive(true);

        FillData();
        LayoutRebuilder.ForceRebuildLayoutImmediate(myScrollRect.content);
        myScrollRect.normalizedPosition = new Vector2(0, 1);
        myScrollRect.velocity = new Vector2(0, 0);
    }

    private void FillData() {
        string countryRegionName = DateManager.Instance.currentlySelectedCountry.name;
        CountryInfoData liveCountryInfoData = DateManager.Instance.liveCountryInfoData;
        countryInfoDataIndex = liveCountryInfoData.GetCountryRegionIndex(countryRegionName);

        string plugInfo = liveCountryInfoData.plugInfo[countryInfoDataIndex];
        plugText.text = plugInfo;
        for(int i = 0; i < plugsImages.Length; i++) {
            plugsImages[i].gameObject.SetActive(false);
        }

        for(int i = 0; i < plugInfo.Length; i++) {
            char character = plugInfo[i];
            for(int j = 0; j < plugsImages.Length; j++) {
                Image image = plugsImages[j];
                if(image.sprite.name.Equals(character.ToString(), System.StringComparison.OrdinalIgnoreCase)) {
                    image.gameObject.SetActive(true);
                    break;
                }
            }
        }

        flagHolder.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/flags/" + countryRegionName + ".png");
        regions = liveCountryInfoData.countryRegions[countryInfoDataIndex].Split('|');
        if(regions.Length == 0) {
            regions = new string[1];
            regions[0] = liveCountryInfoData.countryRegions[countryInfoDataIndex];
        }
        countryInfoHeather.text = regions[0];
        NameInfoHeather.text = countryRegionName;

        continentText.text = liveCountryInfoData.continentInfo[countryInfoDataIndex];
        for(int i = 0; i < continents.Length; i++) {
            if(continents[i].continentName == liveCountryInfoData.continentInfo[countryInfoDataIndex]) {
                continentText.color = continents[i].color;
                break;
            }
        }

        theGoodText.text = liveCountryInfoData.TheGood[countryInfoDataIndex];
        theBadText.text = liveCountryInfoData.TheBad[countryInfoDataIndex];
        theUglyText.text = liveCountryInfoData.TheUgly[countryInfoDataIndex];

        currencyText.text = liveCountryInfoData.currencyInfo[countryInfoDataIndex];
        currencyIconText.text = liveCountryInfoData.currencySymbol[countryInfoDataIndex];

    }

    public void OnPointerDown(PointerEventData eventData) {
        if(!isDragging) {
            isDragging = true;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRectTransform, eventData.position, eventData.pressEventCamera, out originalLocalPointerPosition);
            originalPanelLocalPosition = panelRectTransform.localPosition;
        }
    }

    public void OnDrag(PointerEventData eventData) {
        if(!isDragging) { return; }


        Vector2 localPointerPosition;
        if(RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRectTransform, eventData.position, eventData.pressEventCamera, out localPointerPosition)) {

            // Calculate the new y position
            float newY = originalPanelLocalPosition.y + (localPointerPosition.y - originalLocalPointerPosition.y);

            // Clamp the new y position to stay within the bottom limit
            float newYClamped = Mathf.Clamp(newY, bottomPadding, topPadding);

            // Set the new local position with smoothing
            float smoothY = Mathf.Lerp(panelRectTransform.localPosition.y, newYClamped, dragSpeed * Time.deltaTime);
            panelRectTransform.localPosition = new Vector2(originalPanelLocalPosition.x, smoothY);
        }
    }


    public void OnPointerUp(PointerEventData eventData) {
        if(isDragging)
            isDragging = false;
    }
}

[System.Serializable]
public class ContinentColor {
    public string continentName;
    public Color color;
}