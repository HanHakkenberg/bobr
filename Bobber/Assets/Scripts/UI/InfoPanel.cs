using System;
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
    public TextMeshProUGUI nationalDishText;
    public Image nationalDishImage;

    [Header("Currency And ATM Info")]
    public TextMeshProUGUI currencyInfo;
    public GameObject[] atmDataDisplay;
    private TextMeshProUGUI[] atmBankNameDisplay;
    private TextMeshProUGUI[] atmWithdrawlFeeDisplay;
    private TextMeshProUGUI[] atmWithdrawlLimitDisplay;

    [Space(10)]
    public TextMeshProUGUI plugText;
    public GameObject[] plugsImages;
    public GridLayoutGroup plugLayoutGroup;

    private int plugStartSize = 220;

    int countryInfoDataIndex;

    [Header("Good Bad Ugly")]
    public TextMeshProUGUI theGoodText;
    public TextMeshProUGUI theBadText;
    public TextMeshProUGUI theUglyText;


    void Start() {
        panelRectTransform = GetComponent<RectTransform>();
        myCanvas = GetComponentInParent<Canvas>();
        canvasRectTransform = myCanvas.GetComponent<RectTransform>();
        myScrollRect = GetComponentInChildren<ScrollRect>();
        GetComponentInChildren<RectMask2D>().enabled = true;


        Vector2 sizeDelta = panelRectTransform.sizeDelta;
        sizeDelta.y = canvasRectTransform.rect.height * 0.8f;
        panelRectTransform.sizeDelta = sizeDelta;
        topPadding = canvasRectTransform.rect.height * 0.3f;
        bottomPadding = -canvasRectTransform.rect.height * 0.42f;

        DateManager.Instance.selectedCountryChanged += SelectedCountryChange;
        gameObject.SetActive(false);

        atmBankNameDisplay = new TextMeshProUGUI[atmDataDisplay.Length];
        atmWithdrawlFeeDisplay = new TextMeshProUGUI[atmDataDisplay.Length];
        atmWithdrawlLimitDisplay = new TextMeshProUGUI[atmDataDisplay.Length];

        for(int i = 0; i < atmDataDisplay.Length; i++) {
            Transform[] children = atmDataDisplay[i].GetComponentsInChildren<Transform>();

            atmBankNameDisplay[i] = children[1].GetComponent<TextMeshProUGUI>();
            atmWithdrawlFeeDisplay[i] = children[2].GetComponent<TextMeshProUGUI>();
            atmWithdrawlLimitDisplay[i] = children[3].GetComponent<TextMeshProUGUI>();
        }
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
        ClearData();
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

    private void ClearData() {
        for(int i = 0; i < atmDataDisplay.Length; i++) {
            atmDataDisplay[i].SetActive(false);
        }
    }

    private void FillData() {
        string countryRegionName = DateManager.Instance.currentlySelectedCountry.name;
        CountryInfoData liveCountryInfoData = DateManager.Instance.liveCountryInfoData;
        countryInfoDataIndex = liveCountryInfoData.GetCountryRegionIndex(countryRegionName);

        #region Plug Info
        string plugInfo = liveCountryInfoData.plugInfo[countryInfoDataIndex];
        if(plugInfo.Length == 1) {
            plugLayoutGroup.cellSize = new Vector2(150, 150);
        } else if(plugInfo.Length > 3) {
            plugLayoutGroup.cellSize = new Vector2(plugStartSize / 3, plugStartSize / 3);
        } else {
            plugLayoutGroup.cellSize = new Vector2(plugStartSize / plugInfo.Length, plugStartSize / plugInfo.Length);
        }

        for(int i = 0; i < plugsImages.Length; i++) {
            plugsImages[i].gameObject.SetActive(false);
        }

        string newPlugText = "Type ";
        for(int i = 0; i < plugInfo.Length; i++) {
            char character = plugInfo[i];
            if(i < plugInfo.Length - 1) {
                newPlugText += character + ", ";
            } else {
                newPlugText += character;
            }

            for(int j = 0; j < plugsImages.Length; j++) {
                GameObject obj = plugsImages[j];
                if(obj.name.Equals(character.ToString(), System.StringComparison.OrdinalIgnoreCase)) {
                    obj.SetActive(true);
                    break;
                }
            }
        }
        plugText.text = newPlugText;
        #endregion

        #region Flag Image
        flagHolder.sprite = Resources.Load<Sprite>("flags/" + countryRegionName);

        float spriteWidth = flagHolder.sprite.rect.width;
        float spriteHeight = flagHolder.sprite.rect.height;

        float aspectRatio = spriteWidth / spriteHeight;

        float currentWidth = flagHolder.rectTransform.rect.width;
        float currentHeight = flagHolder.rectTransform.rect.height;

        float newWidth = currentHeight * aspectRatio;

        flagHolder.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, newWidth);

        Vector2 currentPosition = flagHolder.rectTransform.localPosition;
        flagHolder.rectTransform.localPosition = new Vector2(currentPosition.x - (newWidth - currentWidth) / 2f, currentPosition.y);
        #endregion

        #region Region/Continent Information
        regions = liveCountryInfoData.countryRegions[countryInfoDataIndex].Split('|');
        if(regions.Length == 0) {
            regions = new string[1];
            regions[0] = liveCountryInfoData.countryRegions[countryInfoDataIndex];
        }
        countryInfoHeather.text = regions[0];
        infoText.text = liveCountryInfoData.regionDiscription[countryInfoDataIndex];
        NameInfoHeather.text = countryRegionName;

        continentText.text = liveCountryInfoData.continentInfo[countryInfoDataIndex];
        for(int i = 0; i < continents.Length; i++) {
            if(continents[i].continentName == liveCountryInfoData.continentInfo[countryInfoDataIndex]) {
                continentText.color = continents[i].color;
                break;
            }
        }
        #endregion

        #region TheGoodTheBadTheUgly
        FillTextField(theGoodText, liveCountryInfoData.TheGood[countryInfoDataIndex], "Sadly nothing here.", false);
        FillTextField(theBadText, liveCountryInfoData.TheBad[countryInfoDataIndex], "Luckily nothing here!", false);
        FillTextField(theUglyText, liveCountryInfoData.TheUgly[countryInfoDataIndex], "Luckily nothing here!", false);
        #endregion

        #region Currenty Information
        currencyText.text = liveCountryInfoData.currency[countryInfoDataIndex];
        string currencyIcon = liveCountryInfoData.currencySymbol[countryInfoDataIndex];
        currencyIconText.text = currencyIcon;
        #endregion

        #region National Dish
        nationalDishText.text = liveCountryInfoData.nationalDish[countryInfoDataIndex];
        nationalDishImage.sprite = Resources.Load<Sprite>("NationalDish/" + nationalDishText.text);
        #endregion

        #region ATMData
        string[] atmDataSplit = liveCountryInfoData.atmInformation[countryInfoDataIndex].Split('|');

        for(int i = 0; i < atmDataSplit.Length; i += 3) {
            if(i > atmDataSplit.Length) {
                break;
            }

            if(i == 0) {
                atmDataDisplay[i].SetActive(true);
                atmBankNameDisplay[i].text = atmDataSplit[i] + currencyIcon;
                atmWithdrawlFeeDisplay[i].text = atmDataSplit[i + 1] + currencyIcon;
                atmWithdrawlLimitDisplay[i].text = atmDataSplit[i + 2] + currencyIcon;
            } else {
                atmDataDisplay[i / 3].SetActive(true);
                atmBankNameDisplay[i / 3].text = atmDataSplit[i] + currencyIcon;
                atmWithdrawlFeeDisplay[i / 3].text = atmDataSplit[i + 1] + currencyIcon;
                atmWithdrawlLimitDisplay[i / 3].text = atmDataSplit[i + 2] + currencyIcon;
            }

        }
        #endregion

        AnimationCurve animationCurve = DateManager.Instance._currentData.animationCurves[DateManager.Instance._currentData.GetCountryRegionIndex(countryRegionName)];

        // Get keyframes from the animation curve
        Keyframe[] keyframes = animationCurve.keys;

        // Find maximum time and value
        float maxTime = keyframes[keyframes.Length - 1].time;
        float maxValue = 0f;
        foreach(Keyframe keyframe in keyframes) {
            if(keyframe.value > maxValue)
                maxValue = keyframe.value;
        }

        // Create points at keyframe positions
        for(int i = 0; i < keyframes.Length; i++) {
            // Normalize time and value
            float normalizedTime = keyframes[i].time / maxTime;
            float normalizedValue = keyframes[i].value / maxValue;

            // Calculate anchored position relative to the graph container size
            float x = normalizedTime * (graphContainer.rect.width);
            float y = normalizedValue * (graphContainer.rect.height);

            CreatePoint(new Vector2(x - padding, y - padding));

            // Draw line
            if(i > 0) {
                Vector2 previousPosition = new Vector2(
                    keyframes[i - 1].time / maxTime * (graphContainer.rect.width),
                    keyframes[i - 1].value / maxValue * (graphContainer.rect.height)
                );

                DrawLine(previousPosition, new Vector2(x, y));
            }
        }
    }

    public RectTransform pointPrefab;
    public RectTransform graphContainer;
    public float padding = 5f;


    private void CreatePoint(Vector2 anchoredPosition) {
        // Instantiate point prefab
        RectTransform point = Instantiate(pointPrefab, graphContainer);

        // Set anchored position
        point.anchoredPosition = anchoredPosition;
    }

    private void DrawLine(Vector2 startPos, Vector2 endPos) {
        GameObject line = new GameObject("Line", typeof(Image));
        line.transform.SetParent(graphContainer, false);
        Image lineImage = line.GetComponent<Image>();
        lineImage.color = Color.black;

        RectTransform lineRect = line.GetComponent<RectTransform>();

        // Calculate direction and distance
        Vector2 direction = (endPos - startPos).normalized;
        float distance = Vector2.Distance(startPos, endPos);

        // Set line size and position
        lineRect.sizeDelta = new Vector2(distance, 2f);
        lineRect.anchoredPosition = startPos + direction * distance * 0.5f;
        lineRect.localEulerAngles = new Vector3(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);

        // Adjust position to start from the bottom left
        lineRect.anchorMin = Vector2.zero;
        lineRect.anchorMax = Vector2.zero;
        lineRect.pivot = Vector2.zero;
        lineRect.anchoredPosition = startPos;
    }

    private void FillTextField(TextMeshProUGUI _toFill, string _newText, string _emptyReplacement, bool _disableIfEmpty) {
        if(_newText == "") {
            _toFill.text = _emptyReplacement;
        } else {
            _toFill.text = _newText;
        }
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