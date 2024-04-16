using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteInEditMode]
public class LookAtCenter : MonoBehaviour {
#if UNITY_EDITOR
    public float distance = 1f; // Distance away from the look direction

    private Quaternion originalRotation;

    private void Start() {
        originalRotation = transform.rotation;
    }

    private void Update() {
        if(!Application.isPlaying) {
            LookAtCenterInEditor();
        }
    }

    void LookAtCenterInEditor() {
        if(SceneView.lastActiveSceneView != null) {
            Vector3 centerPosition = Vector3.zero;
            transform.LookAt(centerPosition);
            // Reset global z rotation
            Quaternion newRotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y, originalRotation.eulerAngles.z);
            transform.rotation = newRotation;

            // Calculate new position based on look direction and distance
            Vector3 newPosition = transform.forward * -distance;
            transform.position = newPosition;
        }
    }
#endif
}
