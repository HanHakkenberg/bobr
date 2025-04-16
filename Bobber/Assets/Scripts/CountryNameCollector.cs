using System.Collections.Generic;
using UnityEngine;

public class CountryNameCollector : MonoBehaviour {

    void Awake() {
        List<List<string>> countryGroups = new List<List<string>>();

        foreach(Transform child in transform) {
            List<string> group = new List<string>();
            group.Add(child.name);

            foreach(Transform grandChild in child) {
                group.Add(grandChild.name);
            }

            countryGroups.Add(group);
        }

        DateManager.Instance.countryNames = countryGroups;
    }
}
