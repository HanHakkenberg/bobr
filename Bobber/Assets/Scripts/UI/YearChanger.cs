using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YearChanger : MonoBehaviour {
    public void ChangeYear(int _yearsToAdd) {
        DateManager.Instance.CurrentDate = DateManager.Instance.CurrentDate.AddYears(_yearsToAdd);

        DateManager.Instance.rebuildScrollRect();
    }
}
