using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteInEditMode]
public class LookAtCenter : MonoBehaviour {
#if UNITY_EDITOR
    private void Update() {
        if(!Application.isPlaying) {
            LookAtCenterInEditor();
        }
    }

    void LookAtCenterInEditor() {
        if(SceneView.lastActiveSceneView != null) {
            Vector3 centerPosition = Vector3.zero;
            centerPosition.z = transform.position.z; // Maintain the z position
            gameObject.transform.LookAt(centerPosition);
        }
    }
#endif
}