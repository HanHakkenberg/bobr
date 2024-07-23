using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour {
    public float rotationSpeed = 1f;
    public float startRotationSpeed = 1f;
    public int pcRotationSpeedMultiplier = 800;
    public int pcZoomSpeedMultiplier = 20;
    public float zoomSpeed = 1f;
    public float minZoomDistance = 3.5f;
    public float maxZoomDistance = 25f;
    public float startDistance = 20f;
    public float startHeight = -5;

    public float currentZoomDistance = 20f; // Current distance from camera to target
    public static bool canTurn = true;
    public float decelerationFactor = 0.95f;

    private bool hasStartedRotating = false;

    private Transform parentTransform;

    private float lastTapTime = 0f;
    public float zoomStepSpeed = 10f;
    private float doubleTapDelay = 0.18f; // Time allowed between taps for it to be considered a double-tap
    public float zoomDuration = 0.3f; // Duration of the zoom effect
    private bool isDoubleTapZooming = false;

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
                } else {
                    return;
                }
            } else {
                return;
            }
        }


        normalizedDistance = Mathf.InverseLerp(minZoomDistance, maxZoomDistance, currentZoomDistance);
        if(normalizedDistance < 0.02f) {
            normalizedDistance = 0.02f;
        }

        if(!canTurn) {
            canTurn = true;
            PassiveMovement();
            return;
        }
        RotateCamera();


        ZoomCamera();

        CheckDoubleTap();
    }
    float verticalInput;
    float horizontalInput;
    float swipeDistanceX;
    float swipeDistanceY;

    void PassiveMovement() {
        horizontalInput += swipeDistanceX * rotationSpeed * Time.deltaTime * normalizedDistance;
        verticalInput -= swipeDistanceY * rotationSpeed * Time.deltaTime * normalizedDistance;

        // Decelerate swipe distances
        swipeDistanceX *= decelerationFactor;
        swipeDistanceY *= decelerationFactor;

        verticalInput = Mathf.Clamp(verticalInput, -80, 80);
        parentTransform.rotation = Quaternion.Euler(verticalInput, horizontalInput, 0);
    }

    void RotateCamera() {
        if(!PlayerControllerManager.Instance.MouseOverUI) {
#if UNITY_EDITOR || UNITY_PLAYMODE
            if(Input.GetMouseButton(0)) {
                swipeDistanceX = Input.GetAxis("Mouse X") * pcRotationSpeedMultiplier;
                swipeDistanceY = Input.GetAxis("Mouse Y") * pcRotationSpeedMultiplier;
            }
#else
       if(Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Moved) {
   swipeDistanceX = Input.GetTouch(0).deltaPosition.x;
   swipeDistanceY = Input.GetTouch(0).deltaPosition.y;
          }
#endif
        }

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
        PlayerControllerManager.Instance.isZooming = false;

        if(!PlayerControllerManager.Instance.MouseOverUI) {

#if UNITY_EDITOR || UNITY_PLAYMODE
            zoomInput = Input.GetAxis("Mouse ScrollWheel") * zoomSpeed * pcZoomSpeedMultiplier * normalizedDistance;
#else
            if(Input.touchCount == 2) {
            PlayerControllerManager.Instance.isZooming = true;
                Touch touchZero = Input.GetTouch(0);
                Touch touchOne = Input.GetTouch(1);

                Vector2 touchZeroPrevPos = touchZero.position - touchZero.deltaPosition;
                Vector2 touchOnePrevPos = touchOne.position - touchOne.deltaPosition;

                float prevTouchDeltaMag = (touchZeroPrevPos - touchOnePrevPos).magnitude;
                float touchDeltaMag = (touchZero.position - touchOne.position).magnitude;

                float deltaMagnitudeDiff = prevTouchDeltaMag - touchDeltaMag;

                zoomInput = -(deltaMagnitudeDiff * zoomSpeed * Time.deltaTime * normalizedDistance);
            }
#endif
        }
        currentZoomDistance -= zoomInput;
        currentZoomDistance = Mathf.Clamp(currentZoomDistance, minZoomDistance, maxZoomDistance);

        float normalizedValue = (currentZoomDistance - minZoomDistance) / (maxZoomDistance - minZoomDistance);

        transform.localPosition = new Vector3(0f, startHeight * normalizedValue, -currentZoomDistance);
    }

    void CheckDoubleTap() {
        if(!PlayerControllerManager.Instance.MouseOverUI) {
            // For touch devices
            if(Input.touchCount == 1) {
                Touch touch = Input.GetTouch(0);
                if(touch.phase == TouchPhase.Ended) {
                    if(Time.time - lastTapTime < doubleTapDelay) {
                        // Double-tap detected
                        StartCoroutine(DoubleTapZoomCoroutine());
                    }
                    lastTapTime = Time.time;
                }
            }

#if UNITY_EDITOR || UNITY_STANDALONE
            // For PC
            if(Input.GetMouseButtonDown(0)) {
                if(Time.time - lastTapTime < doubleTapDelay) {
                    // Double-click detected
                    StartCoroutine(DoubleTapZoomCoroutine());
                }
                lastTapTime = Time.time;
            }
#endif
        }
    }

    IEnumerator DoubleTapZoomCoroutine() {
        float elapsedTime = 0;
        float initialZoomDistance = currentZoomDistance;

        // Calculate the target zoom distance
        float targetZoomDistance = Mathf.Clamp(currentZoomDistance - (currentZoomDistance - minZoomDistance) * 0.5f, minZoomDistance, maxZoomDistance);

        while(elapsedTime < zoomDuration) {
            // Lerp to smoothly interpolate between initial and target distances
            currentZoomDistance = Mathf.Lerp(initialZoomDistance, targetZoomDistance, elapsedTime / zoomDuration);

            // Normalized value between 0 and 1
            float normalizedValue = (currentZoomDistance - minZoomDistance) / (maxZoomDistance - minZoomDistance);

            // Update the local position based on the current zoom distance
            transform.localPosition = new Vector3(0f, startHeight * normalizedValue, -currentZoomDistance);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure the final position is set
        currentZoomDistance = targetZoomDistance;
        float finalNormalizedValue = (currentZoomDistance - minZoomDistance) / (maxZoomDistance - minZoomDistance);
        transform.localPosition = new Vector3(0f, startHeight * finalNormalizedValue, -currentZoomDistance);
    }

}