using UnityEngine;

public class CookieInspector : MonoBehaviour
{
    private Transform targetCookie;
    private Vector3 hoverOffset = new Vector3(0, 0.1f, 0.1f);
    private float moveSpeed = 5f;
    private float rotateSpeed = 5f;

    private bool movingToCookie = false;

    [SerializeField] private TypewriterEffect typewriter; // drag into Inspector

    // Called when CookieClicked/NormalCookie sends the cookie object
    public void ToolUsed(GameObject cookie)
    {
        if (cookie == null) return;

        // Start moving tool
        targetCookie = cookie.transform;
        movingToCookie = true;

        // Get cookie description via ICookie
        ICookie cookieInfo = cookie.GetComponent<ICookie>();
        if (cookieInfo != null && typewriter != null)
        {
            typewriter.StartTyping(cookieInfo.GetDescription());
        }
    }

    void Update()
    {
        if (movingToCookie && targetCookie != null)
        {
            // Smoothly move towards cookie
            Vector3 targetPos = targetCookie.position + hoverOffset;
            transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * moveSpeed);

            // Smoothly rotate to face cookie
            Quaternion targetRot = Quaternion.LookRotation(targetCookie.position - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * rotateSpeed);

            // Stop moving once close enough
            if (Vector3.Distance(transform.position, targetPos) < 0.01f)
            {
                movingToCookie = false;
            }
        }
    }
}
