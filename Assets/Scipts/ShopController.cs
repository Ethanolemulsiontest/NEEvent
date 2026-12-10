using TMPro;
using UnityEngine;

public class ShopController : MonoBehaviour
{

    public static ShopController Instance;
    [Header("UI")]
    public GameObject shopPanel;
    public UnityEngine.UI.Button menuButton;
    public Transform shopInventoryGrid, playerInventoryGrid;
    public GameObject shopSlotPrefab;
    public TMP_Text playerMoneyText, shopTitleText;

    private ItemDictionary itemDictionary;
    private ShopNPC currentShop;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        itemDictionary = FindAnyObjectByType<ItemDictionary>();
        shopPanel.SetActive(false);

        if (CurrencyController.Instance != null)
        {
            CurrencyController.Instance.OnGoldChanged += UpdateMoneyDisplay;

            // Display starting gold immediately
            UpdateMoneyDisplay(CurrencyController.Instance.GetGold());
        }
    }

    private void UpdateMoneyDisplay(int amount)
    {
        if(playerMoneyText != null)
        {
            playerMoneyText.text = amount.ToString();
        }
    }

    public void OpenShop(ShopNPC shop)
{
    currentShop = shop;
    shopPanel.SetActive(true);

    // Update the displayed coin balance
    if (CurrencyController.Instance != null)
        {
            UpdateMoneyDisplay(CurrencyController.Instance.GetGold());
            Debug.Log("Current Player Gold: " + CurrencyController.Instance.GetGold());
        }
        else
    {
        Debug.LogError("CurrencyController.Instance is NULL!");
    }
        if (menuButton != null)
        {
            menuButton.interactable = false;
        }
        if (shopTitleText != null) shopTitleText.text = shop.shopkeeperName + "'s Shop";
        RefreshShopDisplay();
        RefreshPlayerInventoryDisplay();
        PauseController.SetPause(true);
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);
        currentShop = null;
        if (menuButton != null)
        {
            menuButton.interactable = true;
        }
        PauseController.SetPause(false);

    }
    public void RefreshShopDisplay()
    {
        if (currentShop == null) return;
        foreach (Transform child in shopInventoryGrid) Destroy(child.gameObject);
        foreach(var stockItem in currentShop.GetCurrentStock())
        {
            if (stockItem.quantity <= 0) continue;
            CreateShopSlot(shopInventoryGrid, stockItem.itemID, stockItem.quantity, true);

        }
    }

    public void RefreshPlayerInventoryDisplay()
    {
        if (currentShop == null) return;

        // Clear existing shop display
        foreach (Transform child in playerInventoryGrid)
            Destroy(child.gameObject);

        // Display normal inventory items
        foreach (Transform slotTransform in InventoryController.Instance.inventoryPanel.transform)
        {
            Slot inventorySlot = slotTransform.GetComponent<Slot>();

            if (inventorySlot?.currentItem != null)
            {
                Item originalItem = inventorySlot.currentItem.GetComponent<Item>();

                CreateShopSlot(
                    playerInventoryGrid,
                    originalItem.ID,
                    originalItem.quantity,
                    false,
                    inventorySlot
                );
            }
        }

        // Display hotbar items
        if (InventoryController.Instance.hotbarPanel != null)
        {
            foreach (Transform slotTransform in InventoryController.Instance.hotbarPanel.transform)
            {
                Slot hotbarSlot = slotTransform.GetComponent<Slot>();

                if (hotbarSlot?.currentItem != null)
                {
                    Item originalItem = hotbarSlot.currentItem.GetComponent<Item>();

                    CreateShopSlot(
                        playerInventoryGrid,
                        originalItem.ID,
                        originalItem.quantity,
                        false,
                        hotbarSlot
                    );
                }
            }
        }
    }

    private void CreateShopSlot(Transform grid, int itemID, int quantity, bool isShop, Slot originalSlot = null)
    {
        GameObject slotObj = Instantiate(shopSlotPrefab, grid);
        GameObject itemPrefab = itemDictionary.GetItemPrefab(itemID);
        if (itemPrefab == null) return;

        GameObject itemInstance = Instantiate(itemPrefab, slotObj.transform);
        RectTransform itemRect = itemInstance.GetComponent<RectTransform>();
        RectTransform slotRect = slotObj.GetComponent<RectTransform>();

        itemRect.anchorMin = Vector2.zero;
        itemRect.anchorMax = Vector2.one;
        itemRect.offsetMin = Vector2.zero;
        itemRect.offsetMax = Vector2.zero;
        itemRect.localScale = Vector3.one;

        Item item = itemInstance.GetComponent<Item>();
        item.quantity = quantity;
        item.UpdateQuantityDisplay();

        int price = isShop ? item.buyPrice : item.GetSellPrice();

        ShopSlot slot = slotObj.GetComponent<ShopSlot>();
        slot.isShopSlot = isShop;
        slot.SetItem(itemInstance, price);

        ItemDragHandler dragHandler = itemInstance.GetComponent<ItemDragHandler>();
        if (dragHandler) dragHandler.enabled = false;

        ShopItemHandler handler = itemInstance.AddComponent<ShopItemHandler>();
        handler.Initialise(isShop);

        if (!isShop) handler.originalInventorySlot = originalSlot;
    }

    public void AddItemToShop(int itemID,int quantity)
    {
        if (!currentShop) return;
        currentShop.AddToStock(itemID, quantity);
        RefreshShopDisplay();
    }
    public bool RemoveItemFromShop(int itemID,int quantity)
    {
        if (!currentShop) return false;
        bool success = currentShop.RemoveFromShopStock(itemID, quantity);
        if (success) RefreshShopDisplay();
        return success;
    }
}
