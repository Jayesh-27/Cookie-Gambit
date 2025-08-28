using UnityEngine;

public class PoisonPotion : MonoBehaviour
{
    private Transform targetCookie;
    private Vector3 hoverOffset = new Vector3(0, 0.1f, 0.1f);
    private float moveSpeed = 2f;
    private float rotateSpeed = 2f;

    private bool movingToCookie = false;
    private bool tilting = false;
    private bool returning = false;

    private Vector3 originalPos;
    private Quaternion originalRot;

    private Quaternion tiltRot;
    private float tiltDuration = 1.0f;
    private float tiltTimer = 0f;

    private TypewriterEffect typewriter;

    void Awake()
    {
        // Save starting position/rotation
        originalPos = transform.position;
        originalRot = transform.rotation;        

        typewriter = GetComponent<TypewriterEffect>();
        if (typewriter == null)
        {
            Debug.LogError("❌ No TypewriterEffect found on PoisonPotion GameObject!");
        }
    }

    public void ToolUsed(GameObject cookie)
    {
        if (cookie == null) return;
        
        // Get CookieInfo from the cookie that was passed in
        CookieInfo targetCookieInfo = cookie.GetComponent<CookieInfo>();
        if (targetCookieInfo == null)
        {
            Debug.LogError("No CookieInfo component found on " + cookie.name);
            return;
        }
        
        // Apply poison effect to the cookie
        targetCookieInfo.ApplyEffect("poison");
        
        targetCookie = cookie.transform;
        movingToCookie = true;
    }

    void Update()
    {
        // Move to cookie
        if (movingToCookie && targetCookie != null)
        {
            Vector3 targetPos = targetCookie.position + hoverOffset;
            transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * moveSpeed);

            Quaternion targetRot = Quaternion.LookRotation(targetCookie.position - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * rotateSpeed);

            if (Vector3.Distance(transform.position, targetPos) < 0.05f)
            {
                movingToCookie = false;

                // Setup tilt
                tiltRot = transform.rotation * Quaternion.Euler(90, 0, 0);
                tiltTimer = 0f;
                tilting = true;

                // Start typing "Poison Applied"
                if (typewriter != null)
                {
                    typewriter.stringArray = new string[] { "Poison Applied" };
                    typewriter.OnTypingComplete += ResetPos; // return after typing
                    typewriter.StopAllCoroutines(); // stop any previous typing
                    typewriter.EndCheck();
                }
                else
                {
                    Debug.Log("💀 Poison Applied!");
                    returning = true; // fallback if no typewriter
                }
            }
        }

        // Tilting phase
        if (tilting)
        {
            tiltTimer += Time.deltaTime / tiltDuration;
            transform.rotation = Quaternion.Slerp(transform.rotation, tiltRot, tiltTimer);

            if (tiltTimer >= 1f)
            {
                tilting = false;
                // returning happens ONLY after typewriter finishes
            }
        }

        // Return to original position
        if (returning)
        {
            transform.position = Vector3.Lerp(transform.position, originalPos, Time.deltaTime * moveSpeed);
            transform.rotation = Quaternion.Slerp(transform.rotation, originalRot, Time.deltaTime * rotateSpeed);

            if (Vector3.Distance(transform.position, originalPos) < 0.05f)
            {
                returning = false;
                Destroy(gameObject);
            }
        }
    }

    private void ResetPos()
    {
        if (typewriter != null)
            typewriter.OnTypingComplete -= ResetPos;

        returning = true;
    }
}
