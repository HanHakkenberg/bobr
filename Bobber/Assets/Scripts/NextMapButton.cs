using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class NextMapButton : MonoBehaviour
{
    public void NextMap() {
        DateManager.Instance.NextMap();
    }
}
