using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MyInteractable : MonoBehaviour
{
    private bool alreadyShown = false;
    public GameObject promptUI;
    // related to dialog UI - may be skipped if reused in other project
    public GameObject dialogUI;
    /// <summary>
    /// instance of player that was involved in that collision
    /// </summary>
    private GameObject playerGameObject;
    /// <summary>
    /// callback that happens when player presses 'E' key. transfers back gameobject that was involved in that collision
    /// </summary>
    public Action<GameObject> OnInteracted;
    public void promptShow()
    {
        promptUI?.SetActive(true);
        alreadyShown = true;
    }
    public void promptHide()
    {
        promptUI?.SetActive(false);
        alreadyShown = false;
    }

    public void dialogHide()
    {        
        dialogUI?.SetActive(false);
    }
    public void dialogShow()
    {
        dialogUI?.SetActive(true);
    }
    public void dialogAssignText(String inText)
    {
        (dialogUI.transform.Find("TextDialog").gameObject.GetComponent<TMPro.TextMeshProUGUI>()).text = inText;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && (alreadyShown == false))
        {
            playerGameObject = other.gameObject;
            promptShow();
        }
    }
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.E) && (alreadyShown == true))
        {
            OnInteracted?.Invoke(playerGameObject);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && (alreadyShown == true))
        {
            playerGameObject = null;
            promptHide();            
        }
        // probably I should add here some additional check that dialog is shown
        dialogHide();
        // input of my simple dialog
        if (PlayerInteraction.inputExpected) PlayerInteraction.inputExpected = false;
    }
}
