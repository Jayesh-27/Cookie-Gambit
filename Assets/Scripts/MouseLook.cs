using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [SerializeField] private float smoothness = 6f; // Higher = faster response, Lower = more smoothing
    [SerializeField] private float startDelay = 0.025f; // Delay before rotation starts when movement begins
    [SerializeField] private float maxZRotation = 15f; // Maximum Z rotation (roll) when looking at corners

    private float xRotation, yRotation, zRotation;
    private float targetXRotation, targetYRotation, targetZRotation;
    private float movementStartTime;
    private bool hasStartedMoving;
    private Vector2 lastMousePosition;

    void Start()
    {
        lastMousePosition = Input.mousePosition;
    }

    void Update()
    {
        // Current mouse position
        Vector2 currentMousePosition = Input.mousePosition;
        
        // Check if mouse has moved significantly
        bool isMouseMoving = Vector2.Distance(currentMousePosition, lastMousePosition) > 1f;

        // Normalize mouse to (-1, 1) range
        float normalizedX = Mathf.InverseLerp(0, Screen.width, currentMousePosition.x) * 2f - 1f;
        float normalizedY = Mathf.InverseLerp(0, Screen.height, currentMousePosition.y) * 2f - 1f;

        // Calculate target rotations
        float newTargetYRotation = Mathf.Clamp(normalizedX * 25f, -25f, 25f);
        float newTargetXRotation = Mathf.Clamp(-normalizedY * 25f, -5f, 30f);
        
        // Calculate Z rotation (roll) based on position
        float newTargetZRotation = 0f;
        
        // Calculate Y influence factor based on screen zones
        float yInfluence = 0f;
        if (normalizedY > -0.5f) // Above 25% of screen
        {
            if (normalizedY >= 0.5f) // Top 25% (75-100%)
            {
                yInfluence = 1f; // Full influence
            }
            else // Middle zone (25-75%)
            {
                // Gradual influence from 0 to 1 as we go from 25% to 75%
                yInfluence = Mathf.InverseLerp(-0.5f, 0.5f, normalizedY);
            }
            
            // Apply Z rotation based on X position and Y influence
            newTargetZRotation = normalizedX * yInfluence * maxZRotation;
            newTargetZRotation = Mathf.Clamp(newTargetZRotation, -maxZRotation, maxZRotation);
        }

        // Handle movement start detection
        if (isMouseMoving && !hasStartedMoving)
        {
            // Mouse just started moving - begin delay timer
            movementStartTime = Time.time;
            hasStartedMoving = true;
        }
        else if (!isMouseMoving)
        {
            // Mouse stopped moving - reset for next movement
            hasStartedMoving = false;
        }

        // Update target rotations (always update, even during delay)
        targetXRotation = newTargetXRotation;
        targetYRotation = newTargetYRotation;
        targetZRotation = newTargetZRotation;

        // Apply rotation only if start delay has passed
        bool canRotate = !hasStartedMoving || (Time.time - movementStartTime >= startDelay);
        
        if (canRotate)
        {
            xRotation = Mathf.Lerp(xRotation, targetXRotation, smoothness * Time.deltaTime);
            yRotation = Mathf.Lerp(yRotation, targetYRotation, smoothness * Time.deltaTime);
            zRotation = Mathf.Lerp(zRotation, targetZRotation, smoothness * Time.deltaTime);
        }

        // Apply rotation
        transform.localRotation = Quaternion.Euler(xRotation, yRotation, zRotation);

        // Update last mouse position
        lastMousePosition = currentMousePosition;
    }
}
