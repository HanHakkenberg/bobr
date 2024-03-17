using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour {
    public float rotationSpeed = 1f; // Speed of rotation
    public float startRotationSpeed = 1f; // Speed of rotation
    public float rotationSpeedPCMultiplier = 1f; // Speed of rotation for PC
    public float zoomSpeed = 1f; // Speed of zooming
    public float minZoomDistance = 3.5f; // Minimum distance for zooming
    public float maxZoomDistance = 25f; // Maximum distance for zooming
    public float startDistance = 20f; // Maximum distance for zooming

    public float currentZoomDistance = 20f; // Current distance from camera to target
    public static bool canTurn = true;

    // Variables to store touch positions for rotation
    private Vector2 touchStart, touchEnd;
    private bool hasStartedRotating = false;

    void Start() {
        transform.position = Vector3.zero - (transform.forward * startDistance);
        currentZoomDistance = Mathf.Clamp(currentZoomDistance, minZoomDistance, maxZoomDistance);
    } 

    bool dragFromOutside;
    void Update() {
        if(PlayerControllerManager.Instance.NoGlobeAction) {
            return;
        }

        if(!hasStartedRotating) {
            if(Input.GetMouseButton(0) || Input.touchCount == 1) {
                hasStartedRotating = true;
            } else {
                RotateSlowly();
                return;
            }
        }

        if(!canTurn) {
            canTurn = true;
            return;
        }
        // Rotate camera slowly until the first touch
        // Check for mouse input on PC
        if(Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer) {
            if(Input.GetMouseButton(0)) {
                RotateCamera();
            }
        }
        // Check for touch input on mobile devices
        else if(Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer) {
            if(Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Moved) {
                RotateCamera();
            }
        }

        // Zoom in/out
        ZoomCamera();
    }

    void RotateCamera() {
        // Check if the input is within the middle 60% of the screen vertically
        float screenHeight = Screen.height;
        float screenMiddle = screenHeight * 0.1f;
        float inputY = 0f;

        if(Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer) {
            // Mouse input on PC
            inputY = Input.mousePosition.y;
        } else if(Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer) {
            // Touch input on mobile devices
            inputY = Input.GetTouch(0).position.y;
        }

        if(inputY > screenMiddle && inputY < screenHeight - screenMiddle) {
            // Calculate rotation based on input
            float swipeDistanceX = 0f;
            float swipeDistanceY = 0f;

            float horizontalInput = 0;
            float verticalInput = 0;
            if(Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer) {
                // Mouse input on PC
                swipeDistanceX = Input.GetAxis("Mouse X");
                swipeDistanceY = Input.GetAxis("Mouse Y");
                horizontalInput = (swipeDistanceX * rotationSpeed * Time.deltaTime * rotationSpeedPCMultiplier) * (currentZoomDistance - (minZoomDistance - 0.5f));
                verticalInput = (swipeDistanceY * rotationSpeed * Time.deltaTime * rotationSpeedPCMultiplier) * (currentZoomDistance - (minZoomDistance - 0.5f));
            } else if(Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer) {
                // Touch input on mobile devices
                swipeDistanceX = Input.GetTouch(0).deltaPosition.x;
                swipeDistanceY = Input.GetTouch(0).deltaPosition.y;
                horizontalInput = (swipeDistanceX * rotationSpeed * Time.deltaTime) * (currentZoomDistance - (minZoomDistance - 0.5f));
                verticalInput = (swipeDistanceY * rotationSpeed * Time.deltaTime) * (currentZoomDistance - (minZoomDistance - 0.5f));
            }

            transform.RotateAround(Vector3.zero, Vector3.up, horizontalInput);
            transform.RotateAround(Vector3.zero, transform.right, -verticalInput);
        }
    }

    void RotateSlowly() {
        // Slowly rotate the camera until the first touch
        transform.RotateAround(Vector3.zero, Vector3.up, startRotationSpeed * Time.deltaTime);
    }

    void ZoomCamera() {
        // Check for mouse input on PC
        if(Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer) {
            // Calculate zoom based on mouse scroll wheel input
            float zoomInput = Input.GetAxis("Mouse ScrollWheel") * zoomSpeed * (currentZoomDistance - minZoomDistance - 0.5f);

            // Calculate the new zoom distance
            float newZoomDistance = currentZoomDistance - zoomInput;

            // Ensure the new zoom distance stays within the limits
            newZoomDistance = Mathf.Clamp(newZoomDistance, minZoomDistance, maxZoomDistance);

            // Calculate the difference in zoom distance
            float zoomDelta = currentZoomDistance - newZoomDistance;

            // Move the camera along its forward direction by the calculated zoom delta
            transform.Translate(transform.forward * zoomDelta, Space.World);

            // Update the current zoom distance
            currentZoomDistance = newZoomDistance;
        }
        // Check for pinch gesture input on mobile devices
        else if(Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer) {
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
                float zoomInput = deltaMagnitudeDiff * zoomSpeed * Time.deltaTime;

                // Calculate the new zoom distance
                float newZoomDistance = currentZoomDistance + zoomInput;

                // Ensure the new zoom distance stays within the limits
                newZoomDistance = Mathf.Clamp(newZoomDistance, minZoomDistance, maxZoomDistance);

                // Calculate the difference in zoom distance
                float zoomDelta = currentZoomDistance - newZoomDistance;

                // Move the camera along its forward direction by the calculated zoom delta
                transform.Translate(transform.forward * zoomDelta, Space.World);

                // Update the current zoom distance
                currentZoomDistance = newZoomDistance;
            }
        }
    }
}
