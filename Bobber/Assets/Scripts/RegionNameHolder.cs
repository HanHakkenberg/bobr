using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RegionNameHolder : MonoBehaviour
{
    public string[] regions;
    public MeshRenderer myRenderer;
    public int[] regionIndex;
    public int defaultIndex = 0;

    private void Awake() {
        myRenderer = GetComponent<MeshRenderer>();

        if(regions.Length == 0) {
            regions = new string[1];
            regions[0] = gameObject.name;
        }

        regionIndex = new int[regions.Length];
    }
}
