using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CountryUnselector : MonoBehaviour
{
    private void OnMouseUp() {
        DateManager.Instance.currentlySelectedCountry = null;
    }
}
