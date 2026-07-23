using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public MyQuestSystem RedBoxBlueBoxQuest = null;
    /// <summary>
    /// do not fill this field in Editor, required to gather input in dialogs
    /// </summary>
    public static bool inputExpected;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1) && (PlayerInteraction.inputExpected))
        {
            RedBoxBlueBoxQuest?.PropagateToState((int)RedBoxBlueBoxQuestStates.PleasePickRedBox);
        } else
            if (Input.GetKeyDown(KeyCode.Alpha2) && (PlayerInteraction.inputExpected))
            {
                RedBoxBlueBoxQuest?.PropagateToState((int)RedBoxBlueBoxQuestStates.PleasePickBlueBox);
            }
    }
}
