using System.Runtime.CompilerServices;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject PlayerPrefab;
    [SerializeField] private GameObject OtherPlayerPrefab;
    [SerializeField] private GameObject[] Players;
    [SerializeField] private Transform[] PlayerPositions;
    [SerializeField] private int NumberOfPlayers = 4;
    [SerializeField] public int RoundNumber = 1;
    [SerializeField] public bool isFirstPhase = true;

    void Start()
    {
        SpawnPlayers(NumberOfPlayers);
        GivePlayerTools(2);
    }
    void SpawnPlayers(int n)
    {
        Players = new GameObject[n];
        for (int i = 0; i < n; i++)
        {
            if (i == 0)
                Players[i] = Instantiate(PlayerPrefab, PlayerPositions[i].transform.position, PlayerPositions[i].transform.rotation);
            else
                Players[i] = Instantiate(OtherPlayerPrefab, PlayerPositions[i].transform.position, PlayerPositions[i].transform.rotation);
        }
    }
    void GivePlayerTools(int n)
    {
        for (int i = 0; i < Players.Length; i++)
        {
            Players[i].GetComponent<PlayerToolManager>().AddTools(n);
        }
    }
}
