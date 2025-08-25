using UnityEngine;

public class CookieClicked : MonoBehaviour
{
    [SerializeField] PlayerManager S_PlayerManager;
    public void ClickedOnCookie()
    {
        S_PlayerManager = FindFirstObjectByType<PlayerManager>();
        
        if (S_PlayerManager != null && S_PlayerManager.SelectedObject != null)
        {
            S_PlayerManager.SelectedObject.SendMessage("ToolUsed");
        }
        else
        {
            Debug.LogError("PlayerManager or SelectedObject is null!");
        }
    }
}
