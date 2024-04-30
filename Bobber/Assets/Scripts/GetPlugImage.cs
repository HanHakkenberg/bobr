using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GetPlugImage : BaseEditor
{
    public GridLayoutGroup plugLayoutGroup;
    public int plugStartSize = 220;

    public GameObject[] plugsImages;

    public override void Initialize() {
        base.Initialize();
    }

    public override void CountryChanged() {
        base.CountryChanged();

        SetPlugImage(myCountryInfoData.data[myCountryIndex]);

        hasChanged.Invoke();
    }

    private void SetPlugImage(string plugType) {
        plugType = plugType.Replace("Type", "").Replace(" ", "").Replace(",", ""); ;

        if(plugType.Length == 1) {
            plugLayoutGroup.cellSize = new Vector2(150, 150);
        } else if(plugType.Length > 3) {
            plugLayoutGroup.cellSize = new Vector2(plugStartSize / 3, plugStartSize / 3);
        } else {
            plugLayoutGroup.cellSize = new Vector2(plugStartSize / plugType.Length, plugStartSize / plugType.Length);
        }

        // Deactivate all plug images
        foreach(var image in plugsImages) {
            image.gameObject.SetActive(false);
        }

        // Activate plug images based on plugType
        for(int i = 0; i < plugType.Length; i++) {
            foreach(var image in plugsImages) {
                if(image.name.Equals(plugType[i].ToString(), System.StringComparison.OrdinalIgnoreCase)) {
                    image.SetActive(true);
                    break;
                }
            }
        }
    }

    public override void RegionChanged() {
        base.RegionChanged();
        if(myCountryInfoData.data[myRegionIndex] == "") {
            SetPlugImage(myCountryInfoData.data[myCountryIndex]);
        } else{
            SetPlugImage(myCountryInfoData.data[myRegionIndex]);
        }

        hasChanged.Invoke();
    }
}
