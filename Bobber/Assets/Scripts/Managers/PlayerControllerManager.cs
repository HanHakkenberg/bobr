using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerControllerManager : MonoBehaviour {
    private static PlayerControllerManager _instance;
    public static PlayerControllerManager Instance {
        get {
            if(_instance == null) {
                _instance = FindObjectOfType<PlayerControllerManager>();
                if(_instance == null) {
                    GameObject singletonObject = new GameObject(typeof(PlayerControllerManager).Name);
                    _instance = singletonObject.AddComponent<PlayerControllerManager>();
                }
            }
            return _instance;
        }
        set {
            _instance = value;
        }
    }

    public bool isDragging = false;
    public bool IsDragging {
        get { return isDragging; }
    }

    private bool mouseOverUI = false;
    public bool MouseOverUI {
        get { return mouseOverUI; }
    }

    public bool isZooming = false;

    private void Awake() {
        // Check if an instance already exists
        if(_instance != null && _instance != this) {
            // If yes, destroy this instance
            Destroy(gameObject);
            return;
        }

        // Set this instance as the singleton instance
        _instance = this;

        // Don't destroy this GameObject when loading new scenes
        DontDestroyOnLoad(gameObject);
    }

    private bool isPointerDown = false;
    private float pointerDownTime = 0f;
    private float longPressDuration = 0.1f;

    void Update() {
        if(IsPointerOverUIObject() && !isDragging) {
            mouseOverUI = true;
        } else if(isPointerDown == false) {
            mouseOverUI = false;
        }

        if(Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)) {
            isPointerDown = true;
            pointerDownTime = Time.time;
            if(EventSystem.current.IsPointerOverGameObject()) {
                mouseOverUI = true;
            }
        } else if(Input.GetMouseButtonUp(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Ended)) {
            isPointerDown = false;
            isDragging = false;
            mouseOverUI = false;
        }


        if(isPointerDown && Time.time - pointerDownTime > longPressDuration) {
            isDragging = true;
        }
    }

    bool IsPointerOverUIObject() {
#if UNITY_EDITOR || UNITY_PLAYMODE
        return EventSystem.current.IsPointerOverGameObject();
#else
        if(Input.touchCount > 0) {
            Touch touch = Input.GetTouch(0); // Consider the first touch
            PointerEventData eventDataCurrentPosition = new PointerEventData(EventSystem.current);
            eventDataCurrentPosition.position = new Vector2(touch.position.x, touch.position.y);
            return EventSystem.current.IsPointerOverGameObject(touch.fingerId);
        }
        return false;
#endif
    }
}