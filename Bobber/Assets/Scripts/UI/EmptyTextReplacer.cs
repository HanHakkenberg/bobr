using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class EmptyTextReplacer : MonoBehaviour {
    public TextMeshProUGUI[] toChange;
    public bool onlyIfAllEmpty;

    public UnityEvent notEmptyEvent;
    public UnityEvent emptyEvent;


    void Start() {
        if(toChange.Length == 0) {
            toChange = new TextMeshProUGUI[1];
            toChange[0] = GetComponent<TextMeshProUGUI>();
        }

        if(toChange == null) {
            Debug.LogError("No Textmesh");
        }
    }

    public void CheckIfEmpty() {
        if(onlyIfAllEmpty) {
            for(int i = 0; i < toChange.Length; i++) {
                if(toChange[i].text != "") {
                    notEmptyEvent.Invoke();
                    return;
                }
            }
        } else {
            for(int i = 0; i < toChange.Length; i++) {
                if(toChange[i].text == "") {
                    emptyEvent.Invoke();
                    return;
                }
            }
        }
        notEmptyEvent.Invoke();
    }
}