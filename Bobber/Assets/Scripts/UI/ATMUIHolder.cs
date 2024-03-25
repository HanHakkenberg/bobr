using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ATMUIHolder : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI withdrawlFee;
    [SerializeField] private TextMeshProUGUI withdrawlLimit;
    [SerializeField] private TextMeshProUGUI atmName;
    [SerializeField] private TextMeshProUGUI atmInfo;
    [SerializeField] private GameObject atmInfoObject;

    public void DisableHolder() {
        gameObject.SetActive(false);
    }

    public void SetHolderData(string _atmName, string _withdrawlFee, string _withdrawlLimit, string _atmInfo) {
        withdrawlFee.text = _withdrawlFee;
        withdrawlLimit.text = _withdrawlLimit;
        atmName.text = _atmName;

        if(string.IsNullOrEmpty(_atmInfo) || _atmInfo == " ") {
            atmInfoObject.SetActive(false);
        } else {
            atmInfo.text = _atmInfo;
            atmInfoObject.SetActive(true);
        }

        gameObject.SetActive(true);
    }
}
