
using UnityEngine;

public class QuestItemDropper : MonoBehaviour
{
    [Header("Interaction Settings")]
    public string interactionName = "Gather";
    public float interactionDuration = 5f;

    [Header("Item Settings")]
    public GameObject itemPrefab;
    public Transform dropPoint;
    public int dropAmount = 1;

    [Header("Cooldown Settings")]
    public bool reusable = true;
    public float cooldown = 5f;

    private bool canDrop = true;
    private int playerColliders = 0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerColliders++;

            if (InteractionManager.Instance != null)
            {
                InteractionManager.Instance
                    .RegisterInteractable(this);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerColliders = Mathf.Max(
                0, playerColliders - 1
            );

            if (playerColliders == 0 &&
                InteractionManager.Instance != null)
            {
                InteractionManager.Instance
                    .UnregisterInteractable(this);
            }
        }
    }

    public bool CanInteract()
    {
        return canDrop &&
               itemPrefab != null &&
               dropAmount > 0 &&
               playerColliders > 0 &&
               isActiveAndEnabled;
    }

    public void DropItems()
    {
        if (!CanInteract())
            return;

        canDrop = false;

        Vector3 spawnPosition = dropPoint != null
            ? dropPoint.position
            : transform.position + Vector3.down * 0.5f;

        for (int i = 0; i < dropAmount; i++)
        {
            Vector3 offset = new Vector3(
                Random.Range(-0.2f, 0.2f),
                Random.Range(-0.2f, 0.2f),
                0f
            );

            Instantiate(
                itemPrefab,
                spawnPosition + offset,
                Quaternion.identity
            );
        }

        if (reusable)
        {
            Invoke(nameof(ResetCooldown), cooldown);
        }
    }

    private void ResetCooldown()
    {
        canDrop = true;
    }

    private void OnDisable()
    {
        playerColliders = 0;

        if (InteractionManager.Instance != null)
        {
            InteractionManager.Instance
                .UnregisterInteractable(this);
        }
    }
}
