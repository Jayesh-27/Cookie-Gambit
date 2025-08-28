using System.Net;
using UnityEngine;

public class CookieInfo : MonoBehaviour, ICookie
{
    [SerializeField] private PlayerManager S_PlayerManager;

    public enum CookieType { Normal, Poison, Healing, Golden }
    public enum CookieEffect { None, Poison, Healing, Immutable }

    [Header("Cookie Properties")]
    [SerializeField] public CookieType cookieType = CookieType.Normal;
    [SerializeField] public CookieEffect cookieEffect = CookieEffect.None;

    private void Awake()
    {
        if(S_PlayerManager == null)
            S_PlayerManager = FindFirstObjectByType<PlayerManager>();
        // Golden cookies are always immutable by default
        if (cookieType == CookieType.Golden)
        {
            cookieEffect = CookieEffect.Immutable;
        }
        else
        {
            cookieEffect = CookieEffect.None;
        }
    }

    public void ClickedOnCookie()
    {
        if(S_PlayerManager == null)
            S_PlayerManager = FindFirstObjectByType<PlayerManager>();
        if (S_PlayerManager != null && S_PlayerManager.SelectedObject != null)
        {
            // Pass the cookie gameObject to the selected tool
            S_PlayerManager.SelectedObject.SendMessage("ToolUsed", gameObject);

            Debug.Log($"Cookie clicked: Type = {cookieType}, Current Effect = {cookieEffect}");
        }
        else
        {
            Debug.LogError("PlayerManager or SelectedObject is null!");
            if (S_PlayerManager == null)
                Debug.LogError("PlayerManager is null!");
            else
                Debug.LogError("SelectedObject is null!");
        }
    }
    public void EatCookie()
    {
        if(S_PlayerManager == null)
            S_PlayerManager = FindFirstObjectByType<PlayerManager>();
        
        int health = 0;
        if (cookieType == CookieType.Golden)
        {
            health = S_PlayerManager.health = 4;
            return;
        }
        switch (cookieEffect)
        {
            case CookieEffect.Poison:
                S_PlayerManager.health -= 1;
                break;

            case CookieEffect.Healing:
                S_PlayerManager.health += 1;
                break;

            case CookieEffect.None:
                if (cookieType == CookieType.Normal)
                {
                    return;
                }
                else if (cookieType == CookieType.Poison)
                {
                    S_PlayerManager.health -= 1;
                }
                else if (cookieType == CookieType.Healing)
                {
                    S_PlayerManager.health += 1;
                }
                break;
        }
    }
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
                if (cookieEffect != CookieEffect.Healing)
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
                if (cookieEffect != CookieEffect.Poison)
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
        return $"This cookie is {cookieType}";
    }
}
