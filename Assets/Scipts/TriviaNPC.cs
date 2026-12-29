
using UnityEngine;

public class TriviaNPC : MonoBehaviour, IInteractable
{
    [Header("Trivia UI")]
    public GameObject triviaMenu;
    [Header("Player UI")]
    public GameObject fixedJoystick;
    private bool isTriviaActive = false;

    public bool CanInteract()
    {
        return !isTriviaActive && !PauseController.IsGamePaused;
    }

    public void Interact()
    {
        if (!CanInteract())
            return;

        OpenTrivia();
    }

    private void OpenTrivia()
    {
        if (triviaMenu == null)
        {
            Debug.LogError("TriviaNPC: Trivia Menu is not assigned!");
            return;
        }

        triviaMenu.SetActive(true);

        if (fixedJoystick != null)
            fixedJoystick.SetActive(false);

        PauseController.SetPause(true);
        isTriviaActive = true;
    }

    public void CloseTrivia()
    {
        if (!isTriviaActive)
            return;

        triviaMenu.SetActive(false);

        if (fixedJoystick != null)
            fixedJoystick.SetActive(true);

        PauseController.SetPause(false);
        isTriviaActive = false;
    }
}
