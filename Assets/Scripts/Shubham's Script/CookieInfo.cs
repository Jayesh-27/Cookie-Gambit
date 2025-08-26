using UnityEngine;

public class CookieInfo : MonoBehaviour, ICookie
{
    [SerializeField] private ShubhamPlayerManager S_PlayerManager;

    public enum CookieType { Normal, Poison, Healing, Golden }
    public enum CookieEffect { None, Poison, Healing, Immutable }

    [Header("Cookie Properties")]
    [SerializeField] private CookieType cookieType = CookieType.Normal;
    [SerializeField] private CookieEffect cookieEffect = CookieEffect.None;

    private void Awake()
    {
        // Golden cookies are always immutable by default
        if (cookieType == CookieType.Golden)
        {
            cookieEffect = CookieEffect.Immutable;
        }
    }

    public void ClickedOnCookie()
    {
        S_PlayerManager = FindFirstObjectByType<ShubhamPlayerManager>();

        if (S_PlayerManager != null && S_PlayerManager.SelectedObject != null)
        {
            // Pass the cookie gameObject to the selected tool
            S_PlayerManager.SelectedObject.SendMessage("ToolUsed", gameObject);

            Debug.Log($"Cookie clicked: Type = {cookieType}, Current Effect = {cookieEffect}");
        }
        else
        {
            Debug.LogError("PlayerManager or SelectedObject is null!");
        }
    }

    /// <summary>
    /// Apply effect dynamically from string input (e.g., "Poison", "Healing", "Immutable").
    /// Will ignore if current effect is Immutable.
    /// </summary>
    public void ApplyEffect(string effect)
    {
        if (cookieEffect == CookieEffect.Immutable)
        {
            Debug.Log($"{cookieType} cookie is immutable. Effect cannot be changed.");
            return;
        }

        switch (effect.ToLower())
        {
            case "poison":
                if(cookieEffect != CookieEffect.Healing)
                {
                    cookieEffect = CookieEffect.Poison;
                }
                else
                {
                    cookieEffect = CookieEffect.None;
                }
                    Debug.Log($"{cookieType} cookie effect changed to Poison!");
                break;

            case "healing":
                if(cookieEffect != CookieEffect.Poison)
                {
                    cookieEffect = CookieEffect.Healing;
                }
                else
                {
                    cookieEffect = CookieEffect.None;
                }
                Debug.Log($"{cookieType} cookie effect changed to Healing!");
                break;

            case "immutable":
                cookieEffect = CookieEffect.Immutable;
                Debug.Log($"{cookieType} cookie is now immutable. No future changes allowed!");
                break;

            default:
                cookieEffect = CookieEffect.None;
                Debug.Log($"{cookieType} cookie effect reset to None.");
                break;
        }
    }

    public string GetDescription()
    {
        return $"This cookie is {cookieType} with effect {cookieEffect}.";
    }
}
