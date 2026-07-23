using System;
using UnityEngine;

public class NPCInteraction : MonoBehaviour
{
    private MyInteractable interactPromptComponent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interactPromptComponent = GetComponent<MyInteractable>();
        if (interactPromptComponent != null)
        {
            interactPromptComponent.OnInteracted += InteractedWithNPC;
            
        }
    }
    private MyQuestSystem composeRedBoxBlueBoxQuest()
    {
        MyQuestSystem RedBoxBlueBoxQuest = new MyQuestSystem();
        RedBoxBlueBoxQuest.addQuestState(new MyQuestState
        {
            startState = (int)RedBoxBlueBoxQuestStates.Initial,
            endState = (int)RedBoxBlueBoxQuestStates.PleasePickRedBox,
            performOnTransmission = () => { interactPromptComponent.dialogAssignText("Please pick a Red box"); }
        });
        RedBoxBlueBoxQuest.addQuestState(new MyQuestState
        {
            startState = (int)RedBoxBlueBoxQuestStates.Initial,
            endState = (int)RedBoxBlueBoxQuestStates.PleasePickBlueBox,
            performOnTransmission = () => { interactPromptComponent.dialogAssignText("Please pick a Blue box"); }
        });
        RedBoxBlueBoxQuest.addQuestState(new MyQuestState
        {
            startState = (int)RedBoxBlueBoxQuestStates.PleasePickRedBox,
            endState = (int)RedBoxBlueBoxQuestStates.RedBoxPickedCorrect,
            performOnTransmission = () => { interactPromptComponent.dialogAssignText("You picked Red box as expected"); }
        });
        RedBoxBlueBoxQuest.addQuestState(new MyQuestState
        {
            startState = (int)RedBoxBlueBoxQuestStates.PleasePickBlueBox,
            endState = (int)RedBoxBlueBoxQuestStates.BlueBoxPickedCorrect,
            performOnTransmission = () => { interactPromptComponent.dialogAssignText("You picked Blue box as expected"); }
        });
        // we are tasked to pick blue box but instead picked red box
        RedBoxBlueBoxQuest.addQuestState(new MyQuestState
        {
            startState = (int)RedBoxBlueBoxQuestStates.PleasePickBlueBox,
            endState = (int)RedBoxBlueBoxQuestStates.RedBoxPickedWrong,
            performOnTransmission = () => { interactPromptComponent.dialogAssignText("You were asked to pick blue box but instead picked red box"); }
        });
        RedBoxBlueBoxQuest.addQuestState(new MyQuestState
        {
            startState = (int)RedBoxBlueBoxQuestStates.PleasePickRedBox,
            endState = (int)RedBoxBlueBoxQuestStates.BlueBoxPickedWrong,
            performOnTransmission = () => { interactPromptComponent.dialogAssignText("You were asked to pick red box but instead picked blue box"); }
        });
        RedBoxBlueBoxQuest.addQuestState(new MyQuestState
        {
            startState = (int)RedBoxBlueBoxQuestStates.RedBoxPickedCorrect,
            endState = (int)RedBoxBlueBoxQuestStates.RedBoxPickedCorrect,
            performOnTransmission = () => { interactPromptComponent.dialogAssignText("You picked Red box as expected and won't change your decision"); }
        });
        RedBoxBlueBoxQuest.addQuestState(new MyQuestState
        {
            startState = (int)RedBoxBlueBoxQuestStates.BlueBoxPickedCorrect,
            endState = (int)RedBoxBlueBoxQuestStates.BlueBoxPickedCorrect,
            performOnTransmission = () => { interactPromptComponent.dialogAssignText("You picked Blue box as expected and won't change your decision"); }
        });
        RedBoxBlueBoxQuest.addQuestState(new MyQuestState
        {
            startState = (int)RedBoxBlueBoxQuestStates.BlueBoxPickedWrong,
            endState = (int)RedBoxBlueBoxQuestStates.BlueBoxPickedWrong,
            performOnTransmission = () => { interactPromptComponent.dialogAssignText("You picked Blue box but you should ask later if it was correct"); }
        });
        RedBoxBlueBoxQuest.addQuestState(new MyQuestState
        {
            startState = (int)RedBoxBlueBoxQuestStates.RedBoxPickedWrong,
            endState = (int)RedBoxBlueBoxQuestStates.RedBoxPickedWrong,
            performOnTransmission = () => { interactPromptComponent.dialogAssignText("You picked Red box but you should ask later if it was correct"); }
        });
        RedBoxBlueBoxQuest.addQuestState(new MyQuestState
        {
            startState = (int)RedBoxBlueBoxQuestStates.BlueBoxPickedWrong,
            endState = (int)RedBoxBlueBoxQuestStates.Initial,
            performOnTransmission = () => { interactPromptComponent.dialogAssignText("You picked Blue box but we talked about Red box before. \n Anyway, let's try again"); }
        });
        RedBoxBlueBoxQuest.addQuestState(new MyQuestState
        {
            startState = (int)RedBoxBlueBoxQuestStates.RedBoxPickedWrong,
            endState = (int)RedBoxBlueBoxQuestStates.Initial,
            performOnTransmission = () => { interactPromptComponent.dialogAssignText("You picked Red box but we talked about Blue box before. \n Shall we try again?"); }
        });
        RedBoxBlueBoxQuest.addQuestState(new MyQuestState
        {
            startState = (int)RedBoxBlueBoxQuestStates.RedBoxPickedCorrect,
            endState = (int)RedBoxBlueBoxQuestStates.Initial,
            performOnTransmission = () => { interactPromptComponent.dialogAssignText("You picked Red box as expected. \nThanks a lot, come back any time."); }
        });
        RedBoxBlueBoxQuest.addQuestState(new MyQuestState
        {
            startState = (int)RedBoxBlueBoxQuestStates.BlueBoxPickedCorrect,
            endState = (int)RedBoxBlueBoxQuestStates.Initial,
            performOnTransmission = () => { interactPromptComponent.dialogAssignText("You picked Blue box as expected. \nThanks a lot, come back any time."); }
        });
        return RedBoxBlueBoxQuest;
    }
    private void InteractedWithNPC(GameObject playerReference)
    {
        interactPromptComponent.promptHide();
        interactPromptComponent.dialogShow();
        if (playerReference == null)  {
            interactPromptComponent.dialogAssignText("Is anyone here? Someone pushed me...");
        } else {            
            PlayerInteraction questHolder = playerReference.GetComponent<PlayerInteraction>();
            
            string greeting = "";
            string taskChoice = "May you pick Red Box or Blue Box for me please? \n" +
                    "(1) - Okay, I may pick Red Box.\n" +
                    "(2) - Okay, I may pick Blue Box.\n";
            if (questHolder.RedBoxBlueBoxQuest == null)  {
                greeting = "Seems like we have never met before, let me explain...\n ";
                greeting = greeting + taskChoice;                    
                questHolder.RedBoxBlueBoxQuest = composeRedBoxBlueBoxQuest();
                interactPromptComponent.dialogAssignText(greeting);
                PlayerInteraction.inputExpected = true;
            } else
            {
                switch (questHolder.RedBoxBlueBoxQuest.CurrentQuestState)
                {
                    case (int)RedBoxBlueBoxQuestStates.Initial:
                        {
                            greeting = "Seems like we have talked before, so we try again\n ";
                            greeting = greeting + taskChoice;
                            interactPromptComponent.dialogAssignText(greeting);
                            PlayerInteraction.inputExpected = true;
                            break;
                        }
                    case (int)RedBoxBlueBoxQuestStates.BlueBoxPickedCorrect:
                    case (int)RedBoxBlueBoxQuestStates.RedBoxPickedCorrect:
                    case (int)RedBoxBlueBoxQuestStates.BlueBoxPickedWrong:
                    case (int)RedBoxBlueBoxQuestStates.RedBoxPickedWrong:
                        {
                            questHolder.RedBoxBlueBoxQuest.PropagateToState((int)RedBoxBlueBoxQuestStates.Initial);
                            // message should be shown automatically, just get back to initial state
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
