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
            gameObject.transform.LookAt(Vector3.zero);
        }
    }
#endif
}