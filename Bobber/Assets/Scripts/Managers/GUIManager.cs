using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GUIManager : MonoBehaviour {
    #region Singleton
    private static GUIManager _instance;
    public static GUIManager Instance {
        get {
            if(_instance == null) {
                _instance = FindObjectOfType<GUIManager>();
                if(_instance == null) {
                    GameObject singletonObject = new GameObject(typeof(GUIManager).Name);
                    _instance = singletonObject.AddComponent<GUIManager>();
                }
            }
            return _instance;
        }
        set {
            _instance = value;
        }
    }

    private void AwakenManager() {
        if(_instance != null && _instance != this) {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }
    #endregion
    public delegate void ScrollRectRebuildEvent();
    public event ScrollRectRebuildEvent scrollRectRebuildEvent;
    public Vector2 screenRange;
    public Canvas mainCanvas;

    private void Awake() {
        AwakenManager();
        ResetScreenRangeX();
        ResetScreenRangeY();
    }

    public void ScrollRectRebuild() {
        scrollRectRebuildEvent.Invoke();
    }

    public void ResetScreenRangeX() {
        screenRange.x = -Screen.height;
    }

    public void ResetScreenRangeY() {
        screenRange.y = Screen.height;
    }


    public bool CursorOutsideUIArea() {
        Vector2 cursorPosition = Input.mousePosition;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(mainCanvas.transform as RectTransform, cursorPosition, mainCanvas.worldCamera, out Vector2 localCursorPos);

        if(localCursorPos.y > Instance.screenRange.x && localCursorPos.y < Instance.screenRange.y) {
            return true;
        } else {
            return false;
        }
    }
}
