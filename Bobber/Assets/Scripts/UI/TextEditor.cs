using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TextEditor : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI[] textProTextGUI;
    [SerializeField] private GameObject toDiable;
    [SerializeField] private bool disableIfEmpty = false;
    [SerializeField] private bool disableIfAllEmpty = false;

    public void SetText(string toSet, int index) {
        textProTextGUI[index].text = toSet;

        if(toSet == "") {
            if(disableIfEmpty == true) {
                toDiable.SetActive(false);
                return;
            }


            if(disableIfAllEmpty) {
                for(int i = 0; i < textProTextGUI.Length; i++) {
                    if(textProTextGUI[i].text == "") {
                        toDiable.SetActive(false);
                        return;
                    }
                }
            }
        }

        toDiable.SetActive(true);
    }

    public void SetText(string toSet) {
        textProTextGUI[0].text = toSet;

        if(toSet == "") {
            if(disableIfEmpty == true) {
                toDiable.SetActive(false);
                return;
            }


            if(disableIfAllEmpty) {
                for(int i = 0; i < textProTextGUI.Length; i++) {
                    if(textProTextGUI[i].text == "") {
                        toDiable.SetActive(false);
                        return;
                    }
                }
            }
        }

        toDiable.SetActive(true);
    }
}
