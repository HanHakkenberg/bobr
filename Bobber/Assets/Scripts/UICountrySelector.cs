using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class UICountrySelector : MonoBehaviour {
    public string nameToUse;

    private VisualElement _clickableElement;
    private bool _isWaitingForSecondClick;
    private float _clickDelay = 0.18f;

    public void SelectCountry() {
        DateManager.Instance.SetSelectorWithName(nameToUse);
    }
}