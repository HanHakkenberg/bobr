using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour {
    public float rotationSpeed = 1f; // Speed of rotation
    public float startRotationSpeed = 1f; // Speed of rotation
    public int pcRotationSpeedMultiplier = 800; // Speed of rotation for PC
    public int pcZoomSpeedMultiplier = 20; // Speed of zoom for PC
    public float zoomSpeed = 1f; // Speed of zooming
    public float minZoomDistance = 3.5f; // Minimum distance for zooming
    public float maxZoomDistance = 25f; // Maximum distance for zooming
    public float startDistance = 20f; // Maximum distance for zooming
    public float startHeight = -5; // Maximum distance for zooming

    public float currentZoomDistance = 20f; // Current distance from camera to target
    public static bool canTurn = true;
    public float decelerationFactor = 0.95f;

    private bool hasStartedRotating = false;

    private Transform parentTransform;

    void Start() {
        parentTransform = transform.parent;

        // Set camera's initial position
        currentZoomDistance = Mathf.Clamp(currentZoomDistance, minZoomDistance, maxZoomDistance);
        float normalizedValue = (currentZoomDistance - minZoomDistance) / (maxZoomDistance - minZoomDistance);
        transform.localPosition = new Vector3(0f, startHeight * normalizedValue, -startDistance);
    }

    bool dragFromOutside;
    void Update() {
        if(!hasStartedRotating) {

            RotateSlowly();
            if(!PlayerControllerManager.Instance.MouseOverUI) {
                if(Input.GetMouseButton(0) || Input.touchCount == 1) {
                    hasStartedRotating = true;
                    horizontalInput = parentTransform.eulerAngles.y;
                    Debug.Log(parentTransform.eulerAngles);
                    Debug.Log(parentTransform.rotation);
                    Debug.Log(parentTransform.localEulerAngles);
                } else {
                    return;
                }
            } else {
                return;
            }
        }

        if(PlayerControllerManager.Instance.MouseOverUI) {
            return;
        }

        if(!canTurn) {
            canTurn = true;
            return;
        }

        normalizedDistance = Mathf.InverseLerp(minZoomDistance, maxZoomDistance, currentZoomDistance);
        if(normalizedDistance < 0.02f) {
            normalizedDistance = 0.02f;
        }

        RotateCamera();


        ZoomCamera();
    }
    float verticalInput;
    float horizontalInput;
    float swipeDistanceX;
    float swipeDistanceY;

    void RotateCamera() {

#if UNITY_EDITOR || UNITY_PLAYMODE
        if(Input.GetMouseButton(0)) {
            swipeDistanceX = Input.GetAxis("Mouse X") * pcRotationSpeedMultiplier;
            swipeDistanceY = Input.GetAxis("Mouse Y") * pcRotationSpeedMultiplier;
        } else if(swipeDistanceX + swipeDistanceY < 0.01f) {
            return;
        }
#else
       if(Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Moved) {
   swipeDistanceX = Input.GetTouch(0).deltaPosition.x;
   swipeDistanceY = Input.GetTouch(0).deltaPosition.y;
          }
          else if(swipeDistanceX + swipeDistanceY < 0.1f){   
            return;
          }
#endif

        horizontalInput += swipeDistanceX * rotationSpeed * Time.deltaTime * normalizedDistance;
        verticalInput -= swipeDistanceY * rotationSpeed * Time.deltaTime * normalizedDistance;

        // Decelerate swipe distances
        swipeDistanceX *= decelerationFactor;
        swipeDistanceY *= decelerationFactor;

        verticalInput = Mathf.Clamp(verticalInput, -80, 80);
        parentTransform.rotation = Quaternion.Euler(verticalInput, horizontalInput, 0);
    }

    void RotateSlowly() {
        parentTransform.Rotate(Vector3.up, startRotationSpeed * Time.deltaTime);
    }

    float normalizedDistance;

    void ZoomCamera() {
        float zoomInput = 0f;
#if UNITY_EDITOR || UNITY_PLAYMODE
        zoomInput = Input.GetAxis("Mouse ScrollWheel") * zoomSpeed * pcZoomSpeedMultiplier * normalizedDistance;
#else
            if(Input.touchCount == 2) {
                Touch touchZero = Input.GetTouch(0);
                Touch touchOne = Input.GetTouch(1);

                // Find the position in the previous frame of each touch
                Vector2 touchZeroPrevPos = touchZero.position - touchZero.deltaPosition;
                Vector2 touchOnePrevPos = touchOne.position - touchOne.deltaPosition;

                // Calculate the magnitude of the vector between the touches in each frame
                float prevTouchDeltaMag = (touchZeroPrevPos - touchOnePrevPos).magnitude;
                float touchDeltaMag = (touchZero.position - touchOne.position).magnitude;

                // Calculate the difference in magnitude between the two touches
                float deltaMagnitudeDiff = prevTouchDeltaMag - touchDeltaMag;

                // Calculate zoom input
                zoomInput = -(deltaMagnitudeDiff * zoomSpeed * Time.deltaTime * normalizedDistance);
            }
#endif
        currentZoomDistance -= zoomInput;
        currentZoomDistance = Mathf.Clamp(currentZoomDistance, minZoomDistance, maxZoomDistance);

        float normalizedValue = (currentZoomDistance - minZoomDistance) / (maxZoomDistance - minZoomDistance);

        transform.localPosition = new Vector3(0f, startHeight * normalizedValue, -currentZoomDistance);
    }
}
