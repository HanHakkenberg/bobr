using TMPro;
using UnityEngine;

public class ATMUIHolder : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI[] textSlots;
    [SerializeField] private GameObject atmInfoObject;

    public void SetHolderData(int index, string toSet, bool lastInex) {
        gameObject.SetActive(true);

        if(lastInex == true) {
            if(string.IsNullOrEmpty(toSet) || toSet == " ") {
                atmInfoObject.SetActive(false);
            } else {
                textSlots[index].text = toSet;
                atmInfoObject.SetActive(true);
            }
        } else {
            textSlots[index].text = toSet;
            if(atmInfoObject != null) {
                atmInfoObject.SetActive(false);
            }
        }
    }
}
