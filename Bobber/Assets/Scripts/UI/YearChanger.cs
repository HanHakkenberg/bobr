using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YearChanger : MonoBehaviour {
    public void ChangeYear(int _yearsToAdd) {
        DateManager.Instance.CurrentDate = DateManager.Instance.CurrentDate.AddYears(_yearsToAdd);

        if(DateManager.Instance.yearChanged != null) {
            DateManager.Instance.yearChanged.Invoke();
        }

        DateManager.Instance.resetScrollRect();
    }
}
