using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;



[System.Serializable]
public struct Tools
{
    public int Name;
    public int Rarity;
    public GameObject Prefab;
}
public class PlayersToolsManager : MonoBehaviour
{
    [SerializeField] private Tools[] tools;
    [SerializeField] private GameObject[] toolsPositions;
    [SerializeField] private bool spawn = false;
    [SerializeField] private int n = 2;
    public void AddTools(int n)         // checking for free slots
    {
        for (int i = 0; i < n; i++)     // adding N tools
        {
            int EmptySlot = 0;
            for (int j = 0; j < toolsPositions.Length; j++)
            {
                if (toolsPositions[j].CompareTag("EmptySlot"))
                {
                    EmptySlot = j;
                    break;
                }
                if ((j + 1) == toolsPositions.Length)
                    return;
            }
            int RandomInt = Random.Range(0, 100);
            for (int j = 0; j < tools.Length; j++)      // selecting which tool to add
            {
                if (RandomInt < tools[j].Rarity)
                {
                    Instantiate(tools[j].Prefab, toolsPositions[EmptySlot].transform.position, toolsPositions[EmptySlot].transform.rotation);
                    toolsPositions[EmptySlot].tag = "NotEmpty";
                    break;
                }
            }
        }
    }

    void Update()
    {
        if (spawn)
        {
            AddTools(n);
            spawn = false;
        }
    }
}
