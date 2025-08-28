using UnityEngine;

public class CookieInspector : MonoBehaviour
{
    private Transform targetCookie;
    private Vector3 hoverOffset = new Vector3(0, 0.1f, 0.1f);
    private float moveSpeed = 2f;
    private float rotateSpeed = 2f;
    private PlayerManager S_PlayerManager;
    private bool movingToCookie = false;
    private bool returning = false;

    private Vector3 originalPos;
    private Quaternion originalRot;

    private TypewriterEffect typewriter;

    void Awake()
    {
        // Save starting position/rotation
        originalPos = transform.position;
        originalRot = transform.rotation;

        typewriter = GetComponent<TypewriterEffect>();
        if (typewriter == null)
        {
            Debug.LogError("No TypewriterEffect found on CookieInspector GameObject!");
        }
    }

    public void ToolUsed(GameObject cookie)
    {
        if (cookie == null) return;

        S_PlayerManager = FindAnyObjectByType<PlayerManager>();
        S_PlayerManager.SelectedObject = null;

        targetCookie = cookie.transform;
        movingToCookie = true;

        ICookie cookieInfo = cookie.GetComponent<ICookie>();
        if (cookieInfo != null && typewriter != null)
        {
            Debug.Log("Typing: " + cookieInfo.GetDescription());

            // overwrite stringArray with only this description
            typewriter.stringArray = new string[] { cookieInfo.GetDescription() };

            typewriter.OnTypingComplete += ResetPos;
            typewriter.StopAllCoroutines();
            typewriter.EndCheck();
        }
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

            if (Vector3.Distance(transform.position, targetPos) < 0.01f)
            {
                movingToCookie = false;
            }
        }

        // Return to original position
        if (returning)
        {
            transform.position = Vector3.Lerp(transform.position, originalPos, Time.deltaTime * moveSpeed);
            transform.rotation = Quaternion.Slerp(transform.rotation, originalRot, Time.deltaTime * rotateSpeed);

            if (Vector3.Distance(transform.position, originalPos) < 0.01f)
            {
                returning = false;
                Destroy(gameObject); 
            }
        }
    }

    private void ResetPos()
    {
        Debug.Log("✅ Typing finished!");
        typewriter.OnTypingComplete -= ResetPos;
        returning = true;
    }
}
