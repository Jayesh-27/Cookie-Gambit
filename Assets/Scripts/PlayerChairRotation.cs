using UnityEngine;

public class PlayerChairRotation : MonoBehaviour
{
    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 2f; // Speed of chair rotation
    [SerializeField] private float zTiltRange = 20f; // Maximum Z-axis tilt (15-20 degrees)
    
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private PlayerManager playerManager;
    
    private Vector3 originalRotation;
    private Vector3 targetRotation;
    private Vector3 hiddenRotation;
    private bool isRotating = false;
    private bool isHidden = false;
    
    void Start()
    {
        // Get references
        if (gameManager == null)
            gameManager = GameObject.FindWithTag("GameManager").GetComponent<GameManager>();
        
        if (playerManager == null)
            playerManager = GetComponent<PlayerManager>();
        
        // Store original rotation
        originalRotation = transform.eulerAngles;
        targetRotation = originalRotation;
        
        // Calculate hidden rotation (180° Y + random Z tilt)
        float randomZTilt = Random.Range(-zTiltRange, zTiltRange);
        hiddenRotation = new Vector3(
            originalRotation.x, 
            originalRotation.y + 180f, 
            originalRotation.z + randomZTilt
        );
    }
    
    void Update()
    {
        // Check if we should hide or show the chair
        bool shouldHide = ShouldHideChair();
        
        // Update target rotation based on state
        if (shouldHide && !isHidden)
        {
            // Start hiding
            targetRotation = hiddenRotation;
            isHidden = true;
            isRotating = true;
        }
        else if (!shouldHide && isHidden)
        {
            // Start showing
            targetRotation = originalRotation;
            isHidden = false;
            isRotating = true;
        }
        
        // Smoothly rotate to target
        if (isRotating)
        {
            // Use Quaternion.Slerp for smoother rotation without angle wrapping issues
            transform.rotation = Quaternion.Slerp(
                transform.rotation, 
                Quaternion.Euler(targetRotation), 
                rotationSpeed * Time.deltaTime
            );
            
            // Check if rotation is complete using dot product (more reliable)
            float dotProduct = Quaternion.Dot(transform.rotation, Quaternion.Euler(targetRotation));
            
            if (dotProduct > 0.99f) // Very close to target rotation
            {
                transform.rotation = Quaternion.Euler(targetRotation);
                isRotating = false;
            }
        }
    }
    
    private bool ShouldHideChair()
    {
        // Hide chair when:
        // 1. We're in Phase 1 (isFirstPhase = true)
        // 2. AND it's not this player's turn (isTurn = false)
        
        if (gameManager == null || playerManager == null)
            return false;
            
        return gameManager.isFirstPhase && !playerManager.isTurn;
    }
    
    // Public method to manually set hidden state (useful for bots)
    public void SetHiddenState(bool hidden)
    {
        if (hidden && !isHidden)
        {
            targetRotation = hiddenRotation;
            isHidden = true;
            isRotating = true;
        }
        else if (!hidden && isHidden)
        {
            targetRotation = originalRotation;
            isHidden = false;
            isRotating = true;
        }
    }
    
    // Public method to force immediate rotation (no lerp)
    public void ForceRotation(bool hidden)
    {
        if (hidden)
        {
            transform.rotation = Quaternion.Euler(hiddenRotation);
            targetRotation = hiddenRotation;
            isHidden = true;
        }
        else
        {
            transform.rotation = Quaternion.Euler(originalRotation);
            targetRotation = originalRotation;
            isHidden = false;
        }
        isRotating = false;
    }
    
    // Debug method to test rotation
    [ContextMenu("Test Hide Chair")]
    private void TestHide()
    {
        SetHiddenState(true);
    }
    
    [ContextMenu("Test Show Chair")]
    private void TestShow()
    {
        SetHiddenState(false);
    }
}
