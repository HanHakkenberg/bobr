using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static DateManager;

public class ToolTipEnebler : MonoBehaviour {
    public DataTypeHolder.DataType myDataType;
    public RectTransform myRect;

    public int currentIndex;
    private CountryInfoData myCountryInfoData;

    [TextArea]
    public string staticString = "";


    private void Start() {
        myCountryInfoData = DateManager.Instance.liveCountryInfoData;
        myRect = GetComponent<RectTransform>();
        if(staticString == "") {
            DateManager.Instance.selectedCountryChanged += CountryChanged;
            DateManager.Instance.selectedRegionChanged += RegionChanged;
        }

        GetComponent<Button>().onClick.AddListener(ActivateToolTip);
    }

    public void ActivateToolTip() {
        if(!PlayerControllerManager.Instance.IsDragging) {
            if(staticString == "") {
                int newIndex = currentIndex + GetIndex();
                if(newIndex == -1) {
                    Debug.LogError("No Entry For ToolTip");
                }
                GUIManager.Instance.enebleToolTip.Invoke(myRect.position, myCountryInfoData.data[newIndex]);
            } else {
                GUIManager.Instance.enebleToolTip.Invoke(myRect.position, staticString);
            }
        }
    }

    public virtual void CountryChanged() {
        currentIndex = myCountryInfoData.amountOfRows * DateManager.Instance.currentlySelectedCountryIndex;
    }

    public virtual void RegionChanged() {
        currentIndex = myCountryInfoData.amountOfRows * DateManager.Instance.currentlySelectedRegionIndex;
    }

    public int GetIndex() {
        myCountryInfoData = DateManager.Instance.liveCountryInfoData;
        for(int i = 0; i < myCountryInfoData.dataCollomName.Count; i++) {
            if(myCountryInfoData.dataCollomName.Contains(myDataType.ToString())) {
                return myCountryInfoData.dataCollomName.IndexOf(myDataType.ToString());
            }
        }

        return -1;
    }
}
