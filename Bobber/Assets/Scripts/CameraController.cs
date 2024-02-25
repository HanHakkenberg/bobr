using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour {
    public float rotationSpeed = 1f; // Speed of rotation
    public float zoomSpeed = 1f; // Speed of zooming
    public float minZoomDistance = 5f; // Minimum distance for zooming
    public float maxZoomDistance = 20f; // Maximum distance for zooming
    public float startDistance = 20f; // Maximum distance for zooming

    public float currentZoomDistance; // Current distance from camera to target
    public static bool canTurn = true;

    void Start() {
        transform.position = Vector3.zero - (transform.forward * startDistance);
        currentZoomDistance = startDistance;
    }

    void Update() {
        if(!canTurn) {
            canTurn = true;
            return;
        }
        if(Input.GetMouseButton(0)) {
            RotateCamera();
        }

        // Zoom in/out
        ZoomCamera();
    }

    void RotateCamera() {
        // Calculate rotation based on mouse input
        float horizontalInput = Input.GetAxis("Mouse X") * rotationSpeed;
        float verticalInput = Input.GetAxis("Mouse Y") * rotationSpeed;

        transform.RotateAround(Vector3.zero, Vector3.up, horizontalInput);
        transform.RotateAround(Vector3.zero, transform.right, -verticalInput);
    }

    void ZoomCamera() {
        // Calculate zoom based on mouse scroll wheel input
        float zoomInput = Input.GetAxis("Mouse ScrollWheel") * zoomSpeed * (currentZoomDistance - minZoomDistance);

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
}
