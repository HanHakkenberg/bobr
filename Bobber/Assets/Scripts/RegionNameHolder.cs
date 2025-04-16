using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RegionNameHolder : MonoBehaviour {
    public string[] regions;
    [HideInInspector] public MeshRenderer myRenderer;
    [HideInInspector] public RegionNameHolder[] regionNameHolderChilderen;
    [HideInInspector] public int[] regionIndex;
    public int borderIndex = 1;
    public string defaultIndex;

    private void Awake() {
        myRenderer = GetComponent<MeshRenderer>();
        regionNameHolderChilderen = GetComponentsInChildren<RegionNameHolder>();
        for(int i = 0; i < myRenderer.materials.Length; i++) {
            if(myRenderer.materials[i].name == "Country Edge (Instance)") {
                borderIndex = i;
            }
        }

        if(regions.Length == 0) {
            regions = new string[2];
            if(borderIndex == 1) {
                regions[0] = gameObject.name;
                regions[1] = "Edge";
            } else {
                regions[1] = gameObject.name;
                regions[0] = "Edge";
            }
        }

        regionIndex = new int[regions.Length];

        if(defaultIndex == "") {
            defaultIndex = gameObject.name;
        }
    }

    public void SelectCountry() {
        myRenderer.materials[borderIndex].SetColor("_Color", new Color32(20, 75, 124, 255));
        foreach(var index in regionNameHolderChilderen) {
            if(index != this) {
                index.SelectCountry();
            }
        }
    }

    public void DeSelectCountry() {
        myRenderer.materials[borderIndex].color = Color.black;
        foreach(var index in regionNameHolderChilderen) {
            if(index != this) {
                index.DeSelectCountry();
            }
        }
    }
}
