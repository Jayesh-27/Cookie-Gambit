using UnityEngine;
using System.Collections; // Required for Coroutines

public class SwapTool : MonoBehaviour
{
    private GameObject firstCookie = null;
    private GameObject secondCookie = null;

    // Animation Parameters
    [Header("Swap Animation Settings")]
    [SerializeField] private float animationHeight = 0.5f; // How high the cookies will rise
    [SerializeField] private float animationDuration = 0.5f; // How long the animation takes
    [SerializeField] private float firstCookieRiseOffset = 0.2f; // Offset for first cookie's rise height

    public bool IsSwapComplete { get; private set; }
    private bool isAnimating = false; // To prevent new swaps during animation

    void Start()
    {
        ResetTool();
    }

    public void ToolUsed(GameObject cookie)
    {
        if (isAnimating)
        {
            Debug.Log("SwapTool is currently animating. Please wait.");
            return;
        }

        IsSwapComplete = false;

        if (firstCookie == null)
        {
            firstCookie = cookie;
            Debug.Log("First cookie selected for swapping: " + firstCookie.name);
        }
        else
        {
            secondCookie = cookie;

            if (secondCookie == firstCookie)
            {
                Debug.Log("Cannot select the same cookie twice! First cookie selection has been reset.");
                firstCookie = null;
                secondCookie = null;
                return;
            }

            Debug.Log("Second cookie selected for swapping: " + secondCookie.name);
            StartCoroutine(AnimateSwap()); // Start the animation coroutine
        }
    }

    private IEnumerator AnimateSwap()
    {
        isAnimating = true;
        // Store initial positions
        Vector3 firstCookieInitialPos = firstCookie.transform.position;
        Vector3 secondCookieInitialPos = secondCookie.transform.position;

        // Calculate target rise heights
        Vector3 firstCookieRiseTarget = firstCookieInitialPos + Vector3.up * (animationHeight + firstCookieRiseOffset);
        Vector3 secondCookieRiseTarget = secondCookieInitialPos + Vector3.up * animationHeight;

        // --- Phase 1: Rise Up ---
        float timer = 0f;
        while (timer < animationDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / animationDuration;

            firstCookie.transform.position = Vector3.Lerp(firstCookieInitialPos, firstCookieRiseTarget, progress);
            secondCookie.transform.position = Vector3.Lerp(secondCookieInitialPos, secondCookieRiseTarget, progress);
            yield return null; // Wait for the next frame
        }
        // Ensure they reach the exact target
        firstCookie.transform.position = firstCookieRiseTarget;
        secondCookie.transform.position = secondCookieRiseTarget;

        // --- Phase 2: Swap Horizontal Position ---
        // While still at their risen heights, swap their XZ positions
        Vector3 firstCookieSwapPos = new Vector3(secondCookie.transform.position.x, firstCookie.transform.position.y, secondCookie.transform.position.z);
        Vector3 secondCookieSwapPos = new Vector3(firstCookie.transform.position.x, secondCookie.transform.position.y, firstCookie.transform.position.z);

        // This is where they effectively "move across"
        timer = 0f;
        while (timer < animationDuration) // Use the same duration for horizontal movement
        {
            timer += Time.deltaTime;
            float progress = timer / animationDuration;

            // Lerp between their current risen position and the target risen position at the other's XZ
            firstCookie.transform.position = Vector3.Lerp(firstCookieRiseTarget, firstCookieSwapPos, progress);
            secondCookie.transform.position = Vector3.Lerp(secondCookieRiseTarget, secondCookieSwapPos, progress);
            yield return null;
        }
        firstCookie.transform.position = firstCookieSwapPos;
        secondCookie.transform.position = secondCookieSwapPos;


        // --- Phase 3: Settle Down ---
        timer = 0f;
        while (timer < animationDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / animationDuration;

            // Lerp from their swapped, risen positions back to their swapped ground positions
            firstCookie.transform.position = Vector3.Lerp(firstCookieSwapPos, secondCookieInitialPos, progress);
            secondCookie.transform.position = Vector3.Lerp(secondCookieSwapPos, firstCookieInitialPos, progress);
            yield return null;
        }
        // Ensure they settle at the exact final ground positions
        firstCookie.transform.position = secondCookieInitialPos;
        secondCookie.transform.position = firstCookieInitialPos;


        Debug.Log($"Swapped {firstCookie.name} with {secondCookie.name} with animation.");

        IsSwapComplete = true; // Set to true after animation finishes
        isAnimating = false; // Animation finished

        ResetTool(); // Reset for next use
        Destroy(gameObject);
    }

    public void ResetTool()
    {
        firstCookie = null;
        secondCookie = null;
    }
}