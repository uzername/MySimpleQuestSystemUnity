using UnityEngine;

public class RedBoxInteraction : MonoBehaviour
{
    private MyInteractable interactPromptComponent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interactPromptComponent = GetComponent<MyInteractable>();
        if (interactPromptComponent != null)
        {
            interactPromptComponent.OnInteracted += InteractedWithRedBox;
        }
    }

    private void InteractedWithRedBox(GameObject PlayerObj)
    {
        interactPromptComponent.promptHide();
        interactPromptComponent.dialogShow();
        if (PlayerObj == null)
        {
            interactPromptComponent.dialogAssignText("*You have a sudden sense of derealisation. How can it be possible*");
        }
        else {
            PlayerInteraction questHolder = PlayerObj.GetComponent<PlayerInteraction>();
            // quest was not given
            if (questHolder.RedBoxBlueBoxQuest == null)
            {
                interactPromptComponent.dialogAssignText("*You have no idea about Red box. Girl will explain about it*");
            } else
            {
                switch (questHolder.RedBoxBlueBoxQuest.CurrentQuestState)
                {
                    case (int)RedBoxBlueBoxQuestStates.Initial:
                        {                            
                            interactPromptComponent.dialogAssignText("*You better talk to Girl about it*");
                            break;
                        }
                    case (int)RedBoxBlueBoxQuestStates.PleasePickRedBox:
                        {
                            questHolder.RedBoxBlueBoxQuest.PropagateToState((int)RedBoxBlueBoxQuestStates.RedBoxPickedCorrect);
                            break;
                        }
                    case (int)RedBoxBlueBoxQuestStates.PleasePickBlueBox:
                        {
                            questHolder.RedBoxBlueBoxQuest.PropagateToState((int)RedBoxBlueBoxQuestStates.RedBoxPickedWrong);
                            break;
                        }
                    case (int)RedBoxBlueBoxQuestStates.RedBoxPickedWrong:
                        {
                            questHolder.RedBoxBlueBoxQuest.PropagateToState((int)RedBoxBlueBoxQuestStates.RedBoxPickedWrong);
                            break;
                        }
                    case (int)RedBoxBlueBoxQuestStates.RedBoxPickedCorrect:
                        {
                            questHolder.RedBoxBlueBoxQuest.PropagateToState((int)RedBoxBlueBoxQuestStates.RedBoxPickedCorrect);
                            break;
                        }
                    default:
                        break;
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
