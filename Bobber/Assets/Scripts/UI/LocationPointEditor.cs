#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

[CustomEditor(typeof(LocationPoint))]
public class LocationPointEditor : Editor {
    public override void OnInspectorGUI() {
        base.OnInspectorGUI();

        LocationPoint locationPoint = (LocationPoint)target;

        // Calculate the scale based on the startSize
        float scale = locationPoint.startSize;

        // Update the object's scale in the editor
        Undo.RecordObject(locationPoint.transform, "Scale Change");
        locationPoint.transform.localScale = Vector3.one * scale;
        EditorUtility.SetDirty(locationPoint.transform);

        // Set the sprite of an image based on the PlaceType enum
        if(locationPoint.placeSprites != null && locationPoint.placeSprites.Length > 0) {
            int index = (int)locationPoint.placeType; // Enums are zero-based in arrays
            if(index >= 0 && index < locationPoint.placeSprites.Length) {
                // Get the Image component attached to the same GameObject
                SpriteRenderer image = locationPoint.GetComponent<SpriteRenderer>();
                if(image == null) {
                    Debug.LogWarning("Image component not found on " + locationPoint.gameObject.name);
                    return;
                }
                // Set the sprite of the Image component
                image.sprite = locationPoint.placeSprites[index];
            }
        }
    }
}
#endif