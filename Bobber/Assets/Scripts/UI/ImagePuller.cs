using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ImagePuller : BaseEditor {
    private Dictionary<string, Sprite> posibleImmages = new Dictionary<string, Sprite>();
    public List<Sprite> posibleImmagesList = new List<Sprite>();

    public Image toEddit;
    public Sprite BackupSprite;

    public override void Initialize() {
        toEddit = GetComponent<Image>();

        if(toEddit == null) {
            Debug.LogError("I'm Empty!");
        }

        for(int i = 0; i < posibleImmagesList.Count; i++) {
            posibleImmages.Add(posibleImmagesList[i].name.ToLower(), posibleImmagesList[i]); ;
        }


        base.Initialize();
    }

    public override void RegionChanged() {
        base.RegionChanged();

        if(posibleImmages.ContainsKey(myCountryInfoData.data[myRegionIndex].ToLower())) {
            toEddit.sprite = posibleImmages[myCountryInfoData.data[myRegionIndex].ToLower()];
        } else if(posibleImmages.ContainsKey(myCountryInfoData.data[myCountryIndex].ToLower()) && useCountyIfEmpty) {
            toEddit.sprite = posibleImmages[myCountryInfoData.data[myCountryIndex].ToLower()];
        } else {
            toEddit.sprite = BackupSprite;
        }
        CheckIfEmpty();

        hasChanged.Invoke();
    }

    public override void CountryChanged() {
        base.CountryChanged();
        if(posibleImmages.ContainsKey(myCountryInfoData.data[myCountryIndex].ToLower())) {
            toEddit.sprite = posibleImmages[myCountryInfoData.data[myCountryIndex].ToLower()];
        } else {
            toEddit.sprite = BackupSprite;
        }
        CheckIfEmpty();

        hasChanged.Invoke();
    }

    public override void CheckIfEmpty() {
        if(toEddit.sprite == BackupSprite) {
            isEmpty.Invoke();
        } else {
            isNotEmpty.Invoke();
        }
    }
}
