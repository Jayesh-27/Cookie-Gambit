using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [Header("Clickable Object Tags")]
    [SerializeField]
    private string[] ToolsClickableTags = new string[]
    {
        "CookieInspector"
    };
    [SerializeField]
    private string[] CookiesClickableTags = new string[]
    {
        "NormalCookie",
        "PosionCookie"
    };
    [SerializeField] public int health = 4;
    [SerializeField] private GameManager S_GameManager;
    [SerializeField] private bool isTurn = false;
    [SerializeField] public GameObject SelectedObject;
    private PlayerToolManager S_PlayerToolManager;

    void Start()
    {
        S_GameManager = GameObject.FindWithTag("GameManager").GetComponent<GameManager>(); //
        S_PlayerToolManager = GetComponent<PlayerToolManager>(); //
    }
    void Update()
    {
        if (S_GameManager.isFirstPhase) //
            PhaseOne();
        else
            PhaseTwo();

    }
    void PhaseOne()
    {
        if (!isTurn) //
            return;

        if (Input.GetMouseButtonDown(0))
        {
            if (SelectedObject == null) //
            {
                SelectedObject = CheckClickedObjectIsWhichTool(); //
                if (SelectedObject != null) //
                {
                    Debug.Log("Selected: " + SelectedObject.name); //
                }
                else
                {
                    Debug.Log("No valid tool clicked!"); //
                }
                return;
            }
            GameObject ClickedCookie = CheckClickedObjectIsWhichCookie(); //
            if (ClickedCookie == null) //
                return;

            Debug.Log("Using Cookie: " + ClickedCookie.name); //
            ClickedCookie.SendMessage("ClickedOnCookie"); //
            ClickedCookie = null; // Reset after use //
        }
    }

    void PhaseTwo()
    {
        if (!isTurn)
            return;
        // Player's Turn in Second Phase

        if (Input.GetMouseButtonDown(0))
        {            
            GameObject ClickedCookie = CheckClickedObjectIsWhichCookie();
            if (ClickedCookie == null)
                return;

            Debug.Log("Eating Cookie: " + ClickedCookie.name);
            ClickedCookie.SendMessage("EatCookie"); 
            ClickedCookie = null; // Reset after use //
        }
    }

    private GameObject CheckClickedObjectIsWhichTool()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition); //
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit)) //
        {
            GameObject clickedObject = hit.collider.gameObject; //

            // Check if clicked object has one of our target tags
            for (int i = 0; i < ToolsClickableTags.Length; i++) //
            {
                if (clickedObject.CompareTag(ToolsClickableTags[i])) //
                {
                    Debug.Log("Clicked item number: " + i); //
                    OnObjectClicked(i, clickedObject.name); //
                    return clickedObject;
                }
            }
        }
        return null;
    }
    private GameObject CheckClickedObjectIsWhichCookie()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition); //
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit)) //
        {
            GameObject clickedObject = hit.collider.gameObject; //

            // Check if clicked object has one of our target tags
            for (int i = 0; i < CookiesClickableTags.Length; i++) //
            {
                if (clickedObject.CompareTag(CookiesClickableTags[i])) //
                {
                    Debug.Log("Clicked item number: " + i); //
                    OnObjectClicked(i, clickedObject.name); //
                    return clickedObject;
                }
            }
        }
        return null;
    }
    private void OnObjectClicked(int itemNumber, string objectName)
    {
        // Handle the click event here
        // Add your game logic for when a tool or cookie is clicked
        Debug.Log($"Item {itemNumber} ({objectName}) was clicked!"); //
    }
}