using UnityEngine;

public class PlayerItemCollector : MonoBehaviour
{
    private InventoryController inventoryController;
    void Start()
    {
        inventoryController = FindAnyObjectByType<InventoryController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Item"))
            return;

        Item item = collision.GetComponent<Item>();

        if (item == null || !item.TryStartCollection())
            return;

        bool itemAdded = inventoryController.AddItem(collision.gameObject);

        if (itemAdded)
        {
            item.ShowPopUp();
            Destroy(collision.gameObject);
        }
        else
        {
            item.ResetCollection();
        }
    }
}
