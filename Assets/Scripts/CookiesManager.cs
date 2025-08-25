using UnityEngine;

[System.Serializable]
public struct Cookies
{
    public int Rarity;
    public GameObject Prefab;
}
public class CookiesManager : MonoBehaviour
{
    [SerializeField] private int AddCookiesFrom = 4;
    [SerializeField] private int AddCookiesTill = 8;    [SerializeField] private Cookies[] cookies;
    [SerializeField] private GameObject[] CookiesPositions;
    [SerializeField] private bool spawn = false;
    public void AddCookies(int n)         // checking for free slots
    {
        for (int i = 0; i < n; i++)     // adding N Cookies
        {
            int EmptySlot = 0;
            for (int j = 0; j < CookiesPositions.Length; j++)
            {
                if (CookiesPositions[j].CompareTag("EmptySlot"))
                {
                    EmptySlot = j;
                    break;
                }
                if ((j + 1) == CookiesPositions.Length)
                    return;
            }
            int RandomInt = Random.Range(0, 100);
            for (int j = 0; j < cookies.Length; j++)      // selecting which Cookie to add
            {
                if (RandomInt < cookies[j].Rarity)
                {
                    Instantiate(cookies[j].Prefab, CookiesPositions[EmptySlot].transform.position, CookiesPositions[EmptySlot].transform.rotation);
                    CookiesPositions[EmptySlot].tag = "NotEmpty";
                    break;
                }
            }
        }
    }

    void Update()
    {
        if (spawn)
        {
            AddCookies(Random.Range(AddCookiesFrom, AddCookiesTill));
            spawn = false;
        }
    }
}
