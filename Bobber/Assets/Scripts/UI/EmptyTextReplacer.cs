using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class EmptyTextReplacer : MonoBehaviour {
    public TextEditor[] toChange;
    public bool onlyIfAllEmpty;

    public UnityEvent notEmptyEvent;
    public UnityEvent emptyEvent;


    void Start() {
        if(toChange == null) {
            //Debug.LogError("No Textmesh");
            return;
        }

        for(int i = 0; i < toChange.Length; i++) {
            toChange[i].hasChanged.AddListener(CheckIfEmpty);
        }
    }

    public void CheckIfEmpty() {
        if(onlyIfAllEmpty) {
            for(int i = 0; i < toChange.Length; i++) {
                if(toChange[i].textProTextGUI.text != toChange[i].replaceText) {
                    notEmptyEvent.Invoke();
                    return;
                }
            }
            emptyEvent.Invoke();
        } else {
            for(int i = 0; i < toChange.Length; i++) {
                if(toChange[i].textProTextGUI.text == toChange[i].replaceText) {
                    return;
                }
            }
            notEmptyEvent.Invoke();
            return;
        }
    }
}