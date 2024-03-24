using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TextEditor : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI[] textProTextGUI;
    [SerializeField] private GameObject toDiable;
    [SerializeField] private RectTransform toDiableRect;
    [SerializeField] private bool disableIfEmpty = false;
    [SerializeField] private bool disableIfAllEmpty = false;

    private void Start() {
        toDiableRect = toDiable.GetComponent<RectTransform>();
    }

    public void SetText(string toSet, int index) {
        textProTextGUI[index].text = toSet;

        if(toSet == "") {
            if(disableIfEmpty == true) {
                toDiable.SetActive(false);
                LayoutRebuilder.ForceRebuildLayoutImmediate(toDiableRect);
                return;
            }


            if(disableIfAllEmpty) {
                for(int i = 0; i < textProTextGUI.Length; i++) {
                    if(textProTextGUI[i].text == "") {
                        toDiable.SetActive(false);
                        LayoutRebuilder.ForceRebuildLayoutImmediate(toDiableRect);
                        return;
                    }
                }
            }
        }

        toDiable.SetActive(true);
        LayoutRebuilder.ForceRebuildLayoutImmediate(toDiableRect);
    }

    public void SetText(string toSet) {
        textProTextGUI[0].text = toSet;

        if(toSet == "") {
            if(disableIfEmpty == true) {
                toDiable.SetActive(false);
                LayoutRebuilder.ForceRebuildLayoutImmediate(toDiableRect);
                return;
            }


            if(disableIfAllEmpty) {
                for(int i = 0; i < textProTextGUI.Length; i++) {
                    if(textProTextGUI[i].text == "") {
                        toDiable.SetActive(false);
                        LayoutRebuilder.ForceRebuildLayoutImmediate(toDiableRect);
                        return;
                    }
                }
            }
        }

        toDiable.SetActive(true);
        LayoutRebuilder.ForceRebuildLayoutImmediate(toDiableRect);
    }
}
