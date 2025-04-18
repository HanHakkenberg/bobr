using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SearchBox : MonoBehaviour {
    [SerializeField] private GameObject scrollRect;
    [SerializeField] private GameObject countryItemPrefab;
    [SerializeField] private GameObject noSearchText;
    [SerializeField] private List<List<GameObject>> countryItems = new List<List<GameObject>>();
    [SerializeField] private List<List<string>> countryNames = new List<List<string>>();
    [SerializeField] private TMP_InputField inputCountryName;
    public List<Sprite> posibleImmagesList = new List<Sprite>();

    public void Start() {
        InitializeSeearchbox();
        noSearchText.SetActive(false);
    }

    public void InitializeSeearchbox() {
        GameObject _newCountryItem;
        countryNames = DateManager.Instance.countryNames;
        countryItems = new List<List<GameObject>>();

        // First, create empty sublists
        for(int i = 0; i < countryNames.Count; i++) {
            countryItems.Add(new List<GameObject>());
        }

        // Now, fill the sublists with instantiated items
        for(int i = 0; i < countryNames.Count; i++) {
            for(int j = 0; j < countryNames[i].Count; j++) {
                _newCountryItem = Instantiate(countryItemPrefab, scrollRect.transform);
                SearchImagePuller toEdit = _newCountryItem.GetComponent<SearchImagePuller>();
                toEdit.myText.text = countryNames[i][j];
                toEdit.myUICountrySelector.nameToUse = countryNames[i][0];
                bool foundFlag = false;
                for(int b = 0; b < posibleImmagesList.Count; b++) {
                    if(posibleImmagesList[b].name.ToLower() == countryNames[i][j].ToLower()) {
                        toEdit.image.sprite = posibleImmagesList[b];
                        ResizeImage(toEdit.image);
                        foundFlag = true;
                        break;
                    }
                }

                if(foundFlag == false) {
                    for(int b = 0; b < posibleImmagesList.Count; b++) {
                        if(posibleImmagesList[b].name.ToLower() == countryNames[i][0].ToLower()) {
                            toEdit.image.sprite = posibleImmagesList[b];
                            ResizeImage(toEdit.image);
                            break;
                        }
                    }
                }

                countryItems[i].Add(_newCountryItem);
            }
        }
    }
    public void ResizeImage(Image _toEdit) {
        float spriteWidth = _toEdit.sprite.rect.width;
        float spriteHeight = _toEdit.sprite.rect.height;

        float aspectRatio = spriteWidth / spriteHeight;

        float currentWidth = _toEdit.rectTransform.rect.width;
        float currentHeight = _toEdit.rectTransform.rect.height;

        float newWidth = currentHeight * aspectRatio;

        _toEdit.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, newWidth);

        Vector2 currentPosition = _toEdit.rectTransform.localPosition;
    }

    public void OnSearchCountryChanged() {
        string name = inputCountryName.text.ToLower();

        if(string.IsNullOrWhiteSpace(name)) {
            noSearchText.SetActive(false);
            foreach(var group in countryItems) {
                foreach(GameObject obj in group) {
                    obj.SetActive(true);
                }
            }
            return;
        }

        bool foundMatch = false;

        for(int i = 0; i < countryNames.Count; i++) {
            bool fullMatch = false;

            // Check the first entry (e.g., the country name)
            if(countryNames[i].Count > 0 && countryNames[i][0].ToLower().Contains(name)) {

                fullMatch = true;
                foundMatch = true;
            }

            if(fullMatch) {

                // Enable all GameObjects in this group
                foreach(GameObject obj in countryItems[i]) {
                    obj.SetActive(true);
                }
            } else {

                bool anyMatch = false;

                for(int j = 1; j < countryNames[i].Count; j++) {
                    bool match = countryNames[i][j].ToLower().Contains(name);
                    countryItems[i][j].SetActive(match);
                    if(match) {
                        anyMatch = true;
                        foundMatch = true;
                    }
                }

                // Disable the first item if no full match
                if(countryItems[i].Count > 0) {
                    countryItems[i][0].SetActive(false);
                }

                // If no match at all, disable everything
                if(!anyMatch) {
                    foreach(GameObject obj in countryItems[i]) {
                        obj.SetActive(false);
                    }
                }
            }
        }


        noSearchText.SetActive(!foundMatch);
    }
}
