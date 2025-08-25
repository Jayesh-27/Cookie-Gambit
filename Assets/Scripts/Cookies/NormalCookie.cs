using UnityEngine;

public class NormalCookie : MonoBehaviour, ICookie
{
    [SerializeField] private PlayerManager S_PlayerManager;

    public void ClickedOnCookie()
    {
        S_PlayerManager = FindFirstObjectByType<PlayerManager>();

        if (S_PlayerManager != null && S_PlayerManager.SelectedObject != null)
        {
            S_PlayerManager.SelectedObject.SendMessage("ToolUsed", gameObject);
        }
        else
        {
            Debug.LogError("PlayerManager or SelectedObject is null!");
        }
    }

    public string GetDescription()
    {
        return "This cookie is Normal.";
    }
}
