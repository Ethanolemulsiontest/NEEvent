using UnityEngine;

public class NoticeBoardInteraction : MonoBehaviour
{
    public NoticeBoardUI noticeBoardUI;
    public GameObject interactButton;

    private bool playerNearby;

    private void Start()
    {
        interactButton.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;

            interactButton.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;

            interactButton.SetActive(false);

            noticeBoardUI.CloseNoticeBoard();
        }
    }

    public void Interact()
    {
        if (playerNearby)
        {
            noticeBoardUI.OpenNoticeBoard();
        }
    }
}