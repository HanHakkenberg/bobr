using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LocationPoint : MonoBehaviour
{
    [Range(0f, 1f)] // This attribute constrains the slider's range
    public float locationImportanceMultiplier = 0.5f;
    public float startSize = 1;

    public Sprite[] placeSprites;

    public PlaceType placeType = PlaceType.City;

    public enum PlaceType {
        Capital = 0,
        Sight = 1,
        City = 2,
        NationalPark = 3
    }

    void Start() {
        GetComponent<SpriteRenderer>().sprite = placeSprites[(int)placeType];
    }
}
