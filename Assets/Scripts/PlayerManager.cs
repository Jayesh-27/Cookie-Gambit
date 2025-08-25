using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private GameManager S_GameManager;
    [SerializeField] private bool isTurn = false;
    private PlayerToolManager S_PlayerToolManager;

    void Start()
    {
        S_PlayerToolManager = GetComponent<PlayerToolManager>();
    }
    void Update()
    {
        if (S_GameManager.isFirstPhase)
            PhaseOne();
        else
            PhaseTwo();

    }
    void PhaseOne()
    {
        if (!isTurn)
            return;
        // Player's Turn in First Phase
    }

    void PhaseTwo()
    {
        if (!isTurn)
            return;
        // Player's Turn in Second Phase
    }
}
