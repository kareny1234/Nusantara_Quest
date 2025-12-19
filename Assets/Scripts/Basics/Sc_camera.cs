using UnityEngine;
using UnityEngine.SceneManagement;

public class Sc_Camera : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform target;
    public Vector3 targetOffset = new Vector3(0, 1.5f, 0); // Renamed for clarity (Focus point relative to player)

    [Header("Camera Settings")]
    public float distance = 5.0f;
    public float minDistance = 2.0f;
    public float maxDistance = 10.0f;
    public float mouseSensitivity = 2.0f; // Lowered slightly for smoother feel
    public float scrollSensitivity = 2.0f;

    [Header("Rotation Settings")]
    public float rotationSmoothTime = 0.12f; // Slightly higher for "cinematic" weight
    public float minPitch = -30f; // Increased range slightly
    public float maxPitch = 70f;

    [Header("Collision Settings")]
    public LayerMask collisionLayers; // MAKE SURE TO SET THIS IN INSPECTOR (e.g., "Default", "Ground")
    public float collisionRadius = 0.2f; // Size of camera for collision
    public float collisionOffset = 0.2f; // Buffer from wall

    // Internal Variables
    private float yaw;
    private float pitch;
    private float currentYaw;
    private float currentPitch;
    private float yawVelocity;
    private float pitchVelocity;

    private float targetDistance; // The distance we WANT
    private float currentDistance; // The distance we actually HAVE (after smoothing)
    private float distanceVelocity;

    void Start()
    {
        if (target != null)
        {
            Vector3 angles = transform.eulerAngles;
            yaw = angles.y;
            pitch = angles.x;
            currentYaw = yaw;
            currentPitch = pitch;

            targetDistance = distance;
            currentDistance = distance;
        }

        if(SceneManager.GetActiveScene().name != "HowToPlay")
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void Update()
    {
        // 1. Handle Input in Update to ensure responsiveness
        bool isPaused = false;
        if (Sc_pauseManager.Instance != null) 
        {
            isPaused = Sc_pauseManager.Instance.isPaused;
        }

        if (target == null || isPaused) return;

        HandleInput();
    }

    void LateUpdate()
    {
        // 2. Move Camera in LateUpdate to follow player smoothly after physics
        if (target == null || Sc_pauseManager.Instance.isPaused) return;

        UpdateCameraPosition();
    }

    void HandleInput()
    {
        // Mouse Input
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        // Zoom Input
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        targetDistance -= scroll * scrollSensitivity;
        targetDistance = Mathf.Clamp(targetDistance, minDistance, maxDistance);
    }

    void UpdateCameraPosition()
    {
        // 1. Smooth the Rotation
        currentYaw = Mathf.SmoothDampAngle(currentYaw, yaw, ref yawVelocity, rotationSmoothTime);
        currentPitch = Mathf.SmoothDampAngle(currentPitch, pitch, ref pitchVelocity, rotationSmoothTime);

        Quaternion rotation = Quaternion.Euler(currentPitch, currentYaw, 0);

        // 2. Calculate Position
        // We calculate where the camera WANTS to be based on rotation and target offset
        Vector3 focusPosition = target.position + targetOffset;
        Vector3 direction = rotation * Vector3.back; // Direction from target to camera

        // 3. Handle Distance Smoothing & Collision
        // We smooth the distance separately to handle Zooming nicely
        currentDistance = Mathf.SmoothDamp(currentDistance, targetDistance, ref distanceVelocity, rotationSmoothTime);

        // Calculate the proposed position
        Vector3 desiredPosition = focusPosition + (direction * currentDistance);

        // Check for Collision (AAA Feature: Camera moves in if hits wall)
        float adjustedDistance = CheckCameraCollision(focusPosition, direction, currentDistance);

        // If we hit a wall, we snap instantly (so we don't see inside the wall), otherwise use smooth distance
        if (adjustedDistance < currentDistance)
        {
            desiredPosition = focusPosition + (direction * adjustedDistance);
            // Reset smoothing velocity so it doesn't "spring" back weirdly when leaving the wall
            distanceVelocity = 0f;
            currentDistance = adjustedDistance;
        }

        // 4. Apply Transforms
        transform.position = desiredPosition;
        transform.rotation = rotation; // We use the rotation we calculated, NO LookAt needed.
    }

    float CheckCameraCollision(Vector3 targetPos, Vector3 dir, float maxDist)
    {
        RaycastHit hit;

        // We cast a sphere (SphereCast) instead of a line (Raycast) 
        // This prevents the camera from clipping through corners or thin objects
        if (Physics.SphereCast(targetPos, collisionRadius, dir, out hit, maxDist, collisionLayers))
        {
            // Return distance to hit point minus a small buffer
            return hit.distance - collisionOffset;
        }

        return maxDist;
    }

    // Helper functions for Player Controller
    public Vector3 GetCameraForward()
    {
        Vector3 forward = transform.forward;
        forward.y = 0;
        return forward.normalized;
    }

    public Vector3 GetCameraRight()
    {
        Vector3 right = transform.right;
        right.y = 0;
        return right.normalized;
    }
}