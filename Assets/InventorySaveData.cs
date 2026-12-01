using UnityEngine;

[System.Serializable]
public class InventorySaveData
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int itemID;
    public int slotIndex; //The index of the slot where the item is placed within our inventory
    public int quantity = 1;
}
