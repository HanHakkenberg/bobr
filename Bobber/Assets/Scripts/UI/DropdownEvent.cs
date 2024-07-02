using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class DropdownEvent : MonoBehaviour {
    TMP_Dropdown myDropdown;
    [SerializeField] UnityEvent[] myEvent;
    [SerializeField] UnityEvent enebleEvent;
    [SerializeField] UnityEvent disableEvent;

    void Awake() {
        myDropdown = GetComponent<TMP_Dropdown>();
    }

    public void OnValueChange() {
        if(gameObject.activeSelf == false) {
            return;
        }
        if(myEvent.Length != 0) {
            myEvent[myDropdown.value].Invoke();
        }

        if(myDropdown.value == 0) {
            disableEvent.Invoke();
        } else {
            enebleEvent.Invoke();
        }
    }
}
