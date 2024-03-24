using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.XR;
using System.Xml.Linq;

public class InfoPanel : MonoBehaviour, IPointerDownHandler, IDragHandler {
    public RectTransform panelRectTransform;
    private RectTransform canvasRectTransform;
    public GameObject regionButtons;
    public TextMeshProUGUI MapName;
    public float topPanelRectPadding = 40f;
    public float topInteractionPadding = 200f;
    public float canvasHeight;

    public Sprite questionMark;

    private Vector2 originalLocalPointerPosition;
    private Vector2 originalPanelLocalPosition;

    public float topPadding;
    public float bottomPadding;
    public float collapseToBottom = 200;

    private float dragSpeed = 10f;
    private ScrollRect myScrollRect;
    private RectTransform myScrollRectTransform;
    public float bottomOffsetPercentage = 0.3f;
    public float panelHeightPercent = 0.8f;

    [Header("Main Header")]
    public TextMeshProUGUI NameInfoHeather;

    [Header("Country Info")]
    public TextMeshProUGUI countryInfoHeather;
    public TextMeshProUGUI continentText;
    public TextMeshProUGUI infoText;
    public Image flagHolder;
    public Image countryImage;
    public ContinentColor[] continents;
    private string[] regions;
    private int currentDataIndex = 0;

    [Header("Map Graph")]
    public TextMeshProUGUI dateText;

    [Header("Basic Info")]
    public TextMeshProUGUI currencyText;
    public TextMeshProUGUI currencyIconText;
    public TextMeshProUGUI nationalDishText;
    public Image nationalDishImage;

    [Header("Transport Info")]
    public TextEditor transportInfoText;

    [Header("Car And Rentals Info")]
    public TextEditor carAndRentalsInfoText;

    [Header("Plug Info")]
    public GridLayoutGroup plugLayoutGroup;
    private int plugStartSize = 220;

    public GameObject[] plugsImages;
    public TextMeshProUGUI voltageText;
    public TextMeshProUGUI plugText;

    [Header("Currency And ATM Info")]
    public TextMeshProUGUI currencyInfo;

    public GameObject[] atmDataDisplay;

    private TextMeshProUGUI[] atmBankNameDisplay;
    private TextMeshProUGUI[] atmWithdrawlFeeDisplay;
    private TextMeshProUGUI[] atmWithdrawlLimitDisplay;

    [Header("Good Bad Ugly")]
    public TextMeshProUGUI theGoodText;
    public TextMeshProUGUI theBadText;
    public TextMeshProUGUI theUglyText;

    [Header("Events Dates")]
    public TextMeshProUGUI yearDisplayText;
    public RectTransform dateGraphContainer;

    public GameObject[] eventDateDataDisplay;

    private TextMeshProUGUI[] eventDateNameDisplay;
    private TextMeshProUGUI[] eventDateDisplay;
    private TextMeshProUGUI[] eventLocationDisplay;


    [Header("Color Map Graph")]
    public RectTransform graphContainer;

    [Header("Common Scams")]
    public TextEditor commonScams;


    public float padding = 5f;
    public RectTransform graphPointPrefab;

    void Start() {
        panelRectTransform = GetComponent<RectTransform>();
        GUIManager.Instance.mainCanvas = GetComponentInParent<Canvas>();
        canvasRectTransform = GUIManager.Instance.mainCanvas.GetComponent<RectTransform>();

        myScrollRect = GetComponentInChildren<ScrollRect>();
        GetComponentInChildren<RectMask2D>().enabled = true;

        canvasHeight = canvasRectTransform.rect.height;
        bottomPadding = -(canvasHeight / 2) + bottomPadding;
        topPadding = topPadding * canvasHeight;

        Vector2 sizeDelta = panelRectTransform.sizeDelta;
        sizeDelta.y = canvasHeight * panelHeightPercent;
        panelRectTransform.sizeDelta = sizeDelta;

        DateManager.Instance.selectedCountryChanged += SelectedCountryChange;
        gameObject.SetActive(false);

        GUIManager.Instance.screenRange.y = topInteractionPadding;

        eventDateNameDisplay = new TextMeshProUGUI[atmDataDisplay.Length];
        eventDateDisplay = new TextMeshProUGUI[atmDataDisplay.Length];
        eventLocationDisplay = new TextMeshProUGUI[atmDataDisplay.Length];

        for(int i = 0; i < eventDateDataDisplay.Length; i++) {
            Transform[] children = eventDateDataDisplay[i].GetComponentsInChildren<Transform>();

            eventDateNameDisplay[i] = children[1].GetComponent<TextMeshProUGUI>();
            eventLocationDisplay[i] = children[2].GetComponent<TextMeshProUGUI>();
            eventDateDisplay[i] = children[3].GetComponent<TextMeshProUGUI>();
        }

        atmBankNameDisplay = new TextMeshProUGUI[atmDataDisplay.Length];
        atmWithdrawlFeeDisplay = new TextMeshProUGUI[atmDataDisplay.Length];
        atmWithdrawlLimitDisplay = new TextMeshProUGUI[atmDataDisplay.Length];

        for(int i = 0; i < atmDataDisplay.Length; i++) {
            Transform[] children = atmDataDisplay[i].GetComponentsInChildren<Transform>();

            atmBankNameDisplay[i] = children[1].GetComponent<TextMeshProUGUI>();
            atmWithdrawlFeeDisplay[i] = children[2].GetComponent<TextMeshProUGUI>();
            atmWithdrawlLimitDisplay[i] = children[3].GetComponent<TextMeshProUGUI>();
        }

        yearDisplayText.text = DateManager.Instance.CurrentDate.Year.ToString();
        GUIManager.Instance.scrollRectRebuildEvent += ScrollRectRebuildLayout;
        panelRectTransform.localPosition = new Vector2(originalPanelLocalPosition.x, bottomPadding);

        SetMapName();
    }
    private void ScrollRectRebuildLayout() {
        StartCoroutine(ScrollRectRebuildLayoutCoroutine(false));
    }

    IEnumerator ScrollRectRebuildLayoutCoroutine(bool resetScroll) {
        LayoutRebuilder.ForceRebuildLayoutImmediate(myScrollRect.content);

        yield return new WaitForEndOfFrame();

        LayoutRebuilder.ForceRebuildLayoutImmediate(myScrollRect.content);

        if(resetScroll == true) {
            myScrollRect.normalizedPosition = new Vector2(0, 1);
            myScrollRect.velocity = new Vector2(0, 0);
        }
    }

    public void DisableInfoPanel() {
        ClearData();
        GUIManager.Instance.ResetScreenRangeX();
        GUIManager.Instance.screenRange.y = topInteractionPadding;

        gameObject.SetActive(false);
    }

    public void EnebleInfoPanel() {
        if(gameObject.activeSelf) {
            ClearData();
        } else {
            gameObject.SetActive(true);
        }

        StartFillData();
    }

    public void SelectedCountryChange() {
        if(DateManager.Instance.currentlySelectedCountry == null) {
            DisableInfoPanel();
            return;
        }

        EnebleInfoPanel();
    }

    private void ClearData() {
        ClearMapGraph();
        ClearEventDateGraph();
        for(int i = 0; i < atmDataDisplay.Length; i++) {
            atmDataDisplay[i].SetActive(false);
        }
    }

    private void ClearEventDateGraph() {
        foreach(Transform child in dateGraphContainer.transform) {
            Destroy(child.gameObject);
        }
        for(int i = 0; i < eventDateDataDisplay.Length; i++) {
            eventDateDataDisplay[i].SetActive(false);
        }
    }

    CountryInfoData liveCountryInfoData;
    string countryRegionName;

    int countryInfoDataIndex;
    int regionInfoDataIndex;
    int CheckString(string inputString) => string.IsNullOrEmpty(inputString) ? countryInfoDataIndex : regionInfoDataIndex;

    int startCountryIndex;

    private void StartFillData() {
        countryRegionName = DateManager.Instance.currentlySelectedCountry.name;
        liveCountryInfoData = DateManager.Instance.liveCountryInfoData;
        countryInfoDataIndex = liveCountryInfoData.GetCountryRegionIndex(countryRegionName);

        #region Region/Continent Information
        regions = liveCountryInfoData.countryRegions[countryInfoDataIndex].Split('|');

        if(regions.Length == 0) {
            regions = new string[1];
            regions[0] = liveCountryInfoData.countryRegions[countryInfoDataIndex];
        }

        startCountryIndex = DateManager.Instance._currentData.GetCountryRegionIndex(countryRegionName);
        currentDataIndex = 0;
        NameInfoHeather.text = countryRegionName;
        SetCountryRegionInfo();
        #endregion

        FillData();
    }

    private void FillData() {

        #region Plug Info
        voltageText.text = liveCountryInfoData.VoltageInfo[CheckString(liveCountryInfoData.VoltageInfo[regionInfoDataIndex])];
        string plugInfo = liveCountryInfoData.plugInfo[CheckString(liveCountryInfoData.plugInfo[regionInfoDataIndex])];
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

        #region The Good The Bad The Ugly
        FillTextField(theGoodText, liveCountryInfoData.TheGood[CheckString(liveCountryInfoData.TheGood[regionInfoDataIndex])], "Sadly nothing here.", false);
        FillTextField(theBadText, liveCountryInfoData.TheBad[CheckString(liveCountryInfoData.TheBad[regionInfoDataIndex])], "Luckily nothing here!", false);
        FillTextField(theUglyText, liveCountryInfoData.TheUgly[CheckString(liveCountryInfoData.TheUgly[regionInfoDataIndex])], "Luckily nothing here!", false);
        #endregion

        #region transport Info
        transportInfoText.SetText(liveCountryInfoData.transportInfo[CheckString(liveCountryInfoData.transportInfo[regionInfoDataIndex])]);
        #endregion

        #region Car And Rentals Info
        carAndRentalsInfoText.SetText(liveCountryInfoData.carAndRentalInfo[CheckString(liveCountryInfoData.transportInfo[regionInfoDataIndex])]);
        #endregion

        #region Currenty Information
        currencyText.text = liveCountryInfoData.currency[CheckString(liveCountryInfoData.currency[regionInfoDataIndex])];
        string currencyIcon = liveCountryInfoData.currencySymbol[CheckString(liveCountryInfoData.currencySymbol[regionInfoDataIndex])];
        currencyIconText.text = currencyIcon;
        #endregion

        #region National Dish
        nationalDishText.text = liveCountryInfoData.nationalDish[CheckString(liveCountryInfoData.nationalDish[regionInfoDataIndex])];
        nationalDishImage.sprite = Resources.Load<Sprite>("NationalDish/" + nationalDishText.text);
        if(nationalDishImage.sprite == null) {
            nationalDishImage.sprite = questionMark;
        }
        #endregion

        string[] _dataSplit;

        #region ATMData
        currencyInfo.text = liveCountryInfoData.currencyInfo[CheckString(liveCountryInfoData.currencyInfo[regionInfoDataIndex])];

        _dataSplit = liveCountryInfoData.atmInformation[CheckString(liveCountryInfoData.atmInformation[regionInfoDataIndex])].Split('|');
        if(_dataSplit.Length % 3 == 0) {
            if(_dataSplit.Length > 2) {
                for(int i = 0; i < _dataSplit.Length; i += 3) {
                    if(i > _dataSplit.Length) {
                        break;
                    }

                    if(i == 0) {
                        atmDataDisplay[i].SetActive(true);
                        atmBankNameDisplay[i].text = _dataSplit[i];
                        atmWithdrawlFeeDisplay[i].text = _dataSplit[i + 1];
                        atmWithdrawlLimitDisplay[i].text = _dataSplit[i + 2];
                    } else {
                        atmDataDisplay[i / 3].SetActive(true);
                        atmBankNameDisplay[i / 3].text = _dataSplit[i];
                        atmWithdrawlFeeDisplay[i / 3].text = _dataSplit[i + 1];
                        atmWithdrawlLimitDisplay[i / 3].text = _dataSplit[i + 2];
                    }

                }
            }
        } else {
            Debug.Log("Atm's are incorrectly filled in");
        }
        #endregion

        FillEventAndHolidayData();

        SetMapGraph();

        commonScams.SetText(liveCountryInfoData.commonScams[CheckString(liveCountryInfoData.commonScams[regionInfoDataIndex])]);
        StartCoroutine(ScrollRectRebuildLayoutCoroutine(true));
    }

    private void OnEnable() {
        DateManager.Instance.mapChanged += ClearMapGraph;
        DateManager.Instance.mapChanged += SetMapName;
        DateManager.Instance.mapChanged += SetMapGraph;
    }

    private void OnDisable() {
        DateManager.Instance.mapChanged -= ClearMapGraph;
        DateManager.Instance.mapChanged -= SetMapGraph;
    }

    public void SetMapName() {
        MapName.text = DateManager.Instance._currentData.mapName;
    }

    public void SetCityMode() {
        if(DateManager.Instance._currentlySelectedCountry == null) {
            return;
        }

        if(DateManager.Instance.cityModeEnebled) {
            DateManager.Instance.cityModeEnebled = false;
        } else {
            DateManager.Instance.cityModeEnebled = true;
        }
    }

    public void SetCountryRegionInfo() {
        regionInfoDataIndex = liveCountryInfoData.GetCountryRegionIndex(regions[currentDataIndex]);

        countryImage.sprite = Resources.Load<Sprite>("County Images/" + regions[currentDataIndex]);
        if(countryImage.sprite == null) {
            countryImage.sprite = questionMark;
        }
        countryInfoHeather.text = regions[currentDataIndex];
        infoText.text = liveCountryInfoData.regionDiscription[CheckString(liveCountryInfoData.regionDiscription[regionInfoDataIndex])];
        continentText.text = liveCountryInfoData.continentInfo[CheckString(liveCountryInfoData.continentInfo[regionInfoDataIndex])];

        for(int i = 0; i < continents.Length; i++) {
            if(continents[i].continentName == liveCountryInfoData.continentInfo[CheckString(liveCountryInfoData.continentInfo[regionInfoDataIndex])]) {
                continentText.color = continents[i].color;
                break;
            }
        }


        //Set flag image and size
        Sprite toUse = Resources.Load<Sprite>("flags/" + regions[currentDataIndex]);
        if(toUse == null) {
            toUse = Resources.Load<Sprite>("flags/" + regions[0]);
        }

        if(toUse == null) {
            toUse = questionMark;
        }
        flagHolder.sprite = toUse;
        float spriteWidth = flagHolder.sprite.rect.width;
        float spriteHeight = flagHolder.sprite.rect.height;

        float aspectRatio = spriteWidth / spriteHeight;

        float currentWidth = flagHolder.rectTransform.rect.width;
        float currentHeight = flagHolder.rectTransform.rect.height;

        float newWidth = currentHeight * aspectRatio;

        flagHolder.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, newWidth);

        Vector2 currentPosition = flagHolder.rectTransform.localPosition;
        flagHolder.rectTransform.localPosition = new Vector2(currentPosition.x - (newWidth - currentWidth) / 2f, currentPosition.y);

        if(regions.Length <= 1) {
            regionButtons.SetActive(false);
        } else {
            regionButtons.SetActive(true);
        }
    }

    public void NextRegion(bool toAdd) {
        if(toAdd) {
            currentDataIndex++;
        } else {
            currentDataIndex--;
        }

        if(currentDataIndex == regions.Length) {
            currentDataIndex = 0;
        } else if(currentDataIndex < 0) {
            currentDataIndex = regions.Length - 1;
        }

        ClearData();
        SetCountryRegionInfo();
        FillData();
    }

    public void SetMapGraph() {
        //Keyframe[] _keyframes = DateManager.Instance._currentData.animationCurves[DateManager.Instance._currentData.GetCountryRegionIndex(countryRegionName)].keys;

        ClearMapGraph();
        int newIndex = DateManager.Instance._currentData.GetCountryRegionIndex(regions[currentDataIndex]);
        if(newIndex == -1) {
            return;
        }

        int index = newIndex == -1 ? startCountryIndex : newIndex;
        Keyframe[] _keyframes = DateManager.Instance._currentData.animationCurves[index].keys;
        Keyframe firstKey = new Keyframe();
        for(int i = 0; i < _keyframes.Length; i++) {
            if(i == 0) {
                CreateGraph(graphContainer, _keyframes[i], firstKey, false);
                firstKey = _keyframes[i];
            } else {
                CreateGraph(graphContainer, _keyframes[i], firstKey, true);
                firstKey = _keyframes[i];
            }
        }
    }

    public void ClearMapGraph() {
        foreach(Transform child in graphContainer.transform) {
            Destroy(child.gameObject);
        }
    }

    private void FillEventAndHolidayData() {
        string[] _dataSplit;

        _dataSplit = liveCountryInfoData.eventsAndHolidays[CheckString(liveCountryInfoData.eventsAndHolidays[regionInfoDataIndex])].Split('|');
        if(_dataSplit.Length <= 1) {
            return;
        }
        int currentYear = DateManager.Instance.CurrentDate.Year;
        DateTime startDate = new DateTime(currentYear, 1, 1);

        DateTime currentDate;
        int daysPassed;
        Keyframe key;
        Keyframe firstKey = new Keyframe();
        float randomL;
        string[] dateParts = null;

        for(int i = 0; i < _dataSplit.Length; i += 3) {
            if(i > _dataSplit.Length) {
                break;
            }
            randomL = UnityEngine.Random.Range(0f, 1.0f);

            dateParts = _dataSplit[i + 2].Split('~');
            _dataSplit[i + 2] = dateParts[0].Substring(5);

            if(dateParts.Length > 1) {
                _dataSplit[i + 2] += " ~ " + dateParts[1].Substring(5);
            }

            if(!dateParts[0].Contains(currentYear.ToString())) {
                break;
            }

            for(int c = 0; c < dateParts.Length; c++) {
                currentDate = DateTime.Parse(dateParts[c]);
                daysPassed = (currentDate - startDate).Days;
                key = new Keyframe(daysPassed, randomL);

                if(c == 1) {
                    CreateGraph(dateGraphContainer, key, firstKey, true);
                } else {
                    firstKey = key;
                    CreateGraph(dateGraphContainer, key, firstKey, false);
                }
            }


            if(i == 0) {
                eventDateDataDisplay[i].SetActive(true);
                eventDateNameDisplay[i].text = _dataSplit[i];
                eventDateDisplay[i].text = _dataSplit[i + 1];
                eventLocationDisplay[i].text = _dataSplit[i + 2];
            } else {
                eventDateDataDisplay[i / 3].SetActive(true);
                eventDateNameDisplay[i / 3].text = _dataSplit[i];
                eventDateDisplay[i / 3].text = _dataSplit[i + 1];
                eventLocationDisplay[i / 3].text = _dataSplit[i + 2];
            }
        }
    }

    float maxTime = 365f;
    float maxValue = 1;

    public void CreateGraph(RectTransform _graphContainer, Keyframe[] _keyframes, bool[] connectPoints) {
        // Create points at keyframe positions
        for(int i = 0; i < _keyframes.Length; i++) {
            // Normalize time and value
            float normalizedTime = _keyframes[i].time / maxTime;
            float normalizedValue = _keyframes[i].value / maxValue;

            // Calculate anchored position relative to the graph container size
            float x = normalizedTime * (_graphContainer.rect.width);
            float y = normalizedValue * (_graphContainer.rect.height);

            CreatePoint(new Vector2(x - padding, y - padding), _graphContainer);

            // Draw line
            if(i > 0) {
                if(connectPoints == null || connectPoints[i]) {

                    Vector2 previousPosition = new Vector2(
                        _keyframes[i - 1].time / maxTime * (_graphContainer.rect.width),
                        _keyframes[i - 1].value / maxValue * (_graphContainer.rect.height)
                    );

                    DrawLine(previousPosition, new Vector2(x, y), _graphContainer);
                }
            }
        }
    }

    public void CreateGraph(RectTransform _graphContainer, Keyframe _keyframe, Keyframe _previousKeyframe, bool connectPoints) {
        // Normalize time and value for the current keyframe
        float normalizedTime = _keyframe.time / maxTime;
        float normalizedValue = _keyframe.value / maxValue;

        // Calculate anchored position relative to the graph container size for the current keyframe
        float x = normalizedTime * (_graphContainer.rect.width);
        float y = normalizedValue * (_graphContainer.rect.height);

        CreatePoint(new Vector2(x - padding, y - padding), _graphContainer);

        // Draw line if previous keyframe exists and connectPoints is true
        if(connectPoints) { // Check if _previousKeyframe is not null
            Vector2 previousPosition = new Vector2(
                _previousKeyframe.time / maxTime * (_graphContainer.rect.width),
                _previousKeyframe.value / maxValue * (_graphContainer.rect.height)
            );

            DrawLine(previousPosition, new Vector2(x, y), _graphContainer);
        }
    }

    private void CreatePoint(Vector2 _anchoredPosition, RectTransform _graphContainer) {
        // Instantiate point prefab
        RectTransform point = Instantiate(graphPointPrefab, _graphContainer);

        // Set anchored position
        point.anchoredPosition = _anchoredPosition;
    }

    private void DrawLine(Vector2 startPos, Vector2 endPos, RectTransform _graphContainer) {
        GameObject line = new GameObject("Line", typeof(Image));
        line.transform.SetParent(_graphContainer, false);
        Image lineImage = line.GetComponent<Image>();
        lineImage.color = Color.black;

        RectTransform lineRect = line.GetComponent<RectTransform>();
        lineRect.SetAsFirstSibling();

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
        GUIManager.Instance.screenRange.x = panelRectTransform.localPosition.y + topPanelRectPadding;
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
            GUIManager.Instance.screenRange.x = panelRectTransform.localPosition.y + topPanelRectPadding;
        }
    }

    public void ChangeYear(int _yearsToAdd) {
        DateManager.Instance.CurrentDate = DateManager.Instance.CurrentDate.AddYears(_yearsToAdd);
        yearDisplayText.text = DateManager.Instance.CurrentDate.Year.ToString();

        ClearEventDateGraph();
        FillEventAndHolidayData();

        ScrollRectRebuildLayout();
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

[System.Serializable]
public class ContinentColor {
    public string continentName;
    public Color color;
}