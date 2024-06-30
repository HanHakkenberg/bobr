using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RegionNameHolder : MonoBehaviour {
    public string[] regions;
    public MeshRenderer myRenderer;
    public int[] regionIndex;
    [HideInInspector]public int borderIndex = 1;
    public string defaultIndex;

    private void Awake() {
        myRenderer = GetComponent<MeshRenderer>();
        for(int i = 0; i < myRenderer.materials.Length; i++) {
            if(myRenderer.materials[i].name == "Country Edge (Instance)") {
                borderIndex = i;
            }
        }

        if(regions.Length == 0) {
            regions = new string[2];
            if(borderIndex == 1) {
                regions[0] = gameObject.name;
                regions[1] = "";
            } else {
                regions[1] = gameObject.name;
                regions[0] = "";
            }
        }

        regionIndex = new int[regions.Length];
    }
}
