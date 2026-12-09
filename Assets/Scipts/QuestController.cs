using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Collections;
<<<<<<< Updated upstream
using UnityEditor.SceneManagement;
=======
<<<<<<< HEAD

=======
using UnityEditor.SceneManagement;
>>>>>>> f9b029d237e098a213634af7a32cd4ed6f31b368
>>>>>>> Stashed changes
public class QuestController : MonoBehaviour
{
    public static QuestController Instance { get; private set; }

    public List<QuestProgress> activateQuests = new();

    private QuestUI questUI;
<<<<<<< Updated upstream

    public List<string> handinQuestID = new();
=======
<<<<<<< HEAD
    private InventoryController inventoryController;

=======

    public List<string> handinQuestID = new();
>>>>>>> f9b029d237e098a213634af7a32cd4ed6f31b368
>>>>>>> Stashed changes
    private void Awake()
    {
        // Prevent duplicate QuestControllers
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Preserve quests across scenes
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        ConnectSceneReferences();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(RefreshScene());
    }

    private IEnumerator RefreshScene()
    {
        yield return null;

        ConnectSceneReferences();
    }

    private void ConnectSceneReferences()
    {
        // Find the new scene's Quest UI
        questUI = FindAnyObjectByType<QuestUI>();

        // Remove previous inventory subscription
        if (inventoryController != null)
        {
            inventoryController.OnInventoryChanged
                -= CheckInventoryForQuests;
        }

        inventoryController = InventoryController.Instance;

        // Connect to the current inventory
        if (inventoryController != null)
        {
            inventoryController.OnInventoryChanged
                += CheckInventoryForQuests;
        }

        CheckInventoryForQuests();
    }

    public void AcceptQuest(Quest quest)
    {
        if (IsQuestActive(quest.questID)) return;

        activateQuests.Add(new QuestProgress(quest));

        CheckInventoryForQuests();
    }

    public bool IsQuestActive(string questID)
    {
        return activateQuests.Exists(q => q.QuestID == questID);
    }

    public void CheckInventoryForQuests()
    {
<<<<<<< Updated upstream
        Dictionary<int, int> itemCounts = InventoryController.Instance.GetItemCounts();
        foreach (QuestProgress quest in activateQuests)
        {
=======
<<<<<<< HEAD
        if (inventoryController != null)
        {
            Dictionary<int, int> itemCounts =
                inventoryController.GetItemCounts();

            foreach (QuestProgress quest in activateQuests)
            {
                foreach (QuestObjective questObjective
                         in quest.objectives)
=======
        Dictionary<int, int> itemCounts = InventoryController.Instance.GetItemCounts();
        foreach (QuestProgress quest in activateQuests)
        {
>>>>>>> Stashed changes
            foreach (QuestObjective questObjective in quest.objectives)
            {
                if (questObjective.type != ObjectiveType.CollectItem) continue;
                if (!int.TryParse(questObjective.objectiveID, out int itemID)) continue;

                int newAmount = itemCounts.TryGetValue(itemID, out int count) ? Mathf.Min(count, questObjective.requiredAmount) : 0;

                if (questObjective.currentAmount != newAmount)
<<<<<<< Updated upstream
=======
>>>>>>> f9b029d237e098a213634af7a32cd4ed6f31b368
>>>>>>> Stashed changes
                {
                    if (questObjective.type !=
                        ObjectiveType.CollectItem)
                        continue;

                    if (!int.TryParse(
                        questObjective.objectiveID,
                        out int itemID))
                        continue;

                    int newAmount = itemCounts.TryGetValue(
                        itemID, out int count)
                        ? Mathf.Min(
                            count,
                            questObjective.requiredAmount)
                        : 0;

                    questObjective.currentAmount = newAmount;
                }
            }
<<<<<<< Updated upstream
=======
<<<<<<< HEAD
        }

        if (questUI != null)
        {
            questUI.UpdateQuestUI();
=======
>>>>>>> f9b029d237e098a213634af7a32cd4ed6f31b368
        }
    }

<<<<<<< HEAD
    public void LoadQuestProgress(
        List<QuestProgress> savedQuests)
=======
    public bool IsQuestCompleted(string questID)
    {
        QuestProgress quest = activateQuests.Find(q => q.QuestID == questID);
        return quest != null && quest.objectives.TrueForAll(o => o.IsCompleted);
    }

    //public void HandInQuest(string questID)
    //{
    //    //Try remove required items
    //    if(!RemoveRequiredItemsFromInventory(questID))
    //    {
    //        return;
    //    }
    //    //Remove quest from quest log
    //    QuestProgress quest = activateQuests.Find(q => q.QuestID == questID);
    //    if(quest != null)
    //    {
    //        handinQuestID.Add(questID);
    //        activateQuests.Remove(quest);
    //        questUI.UpdateQuestUI();
    //    }
    //}
    public void HandInQuest(string questID)
    {
        if (!RemoveRequiredItemsFromInventory(questID))
        {
            return;
        }
        QuestProgress quest = activateQuests.Find(q => q.QuestID == questID);

        if (quest != null)
        {
            handinQuestID.Add(questID);
            activateQuests.Remove(quest);
            questUI.UpdateQuestUI();
        }
    }

    public bool IsQuestHandedIn(string questID)
    {
        return handinQuestID.Contains(questID);
    }
    public bool RemoveRequiredItemsFromInventory(string questID)
    {
        QuestProgress quest = activateQuests.Find(q => q.QuestID == questID);
        if (quest == null) return false;

        Dictionary<int, int> requiredItems = new();

        foreach(QuestObjective objective in quest.objectives)
        {
            if(objective.type == ObjectiveType.CollectItem && int.TryParse(objective.objectiveID, out int itemID))
            {
                requiredItems[itemID] = objective.requiredAmount;
            }    
>>>>>>> Stashed changes
        }

        Dictionary<int, int> itemCounts = InventoryController.Instance.GetItemCounts();
        foreach(var item in requiredItems)
        {
            if(itemCounts.GetValueOrDefault(item.Key) < item.Value)
            {
                return false;
            }
        }
        foreach(var itemRequirement in requiredItems)
        {
            //RemoveItemsFromInventory
            InventoryController.Instance.RemoveItemsFromInventory(itemRequirement.Key, itemRequirement.Value);
        }
        return true;
    }

    public bool IsQuestCompleted(string questID)
    {
        QuestProgress quest = activateQuests.Find(q => q.QuestID == questID);
        return quest != null && quest.objectives.TrueForAll(o => o.IsCompleted);
    }

    //public void HandInQuest(string questID)
    //{
    //    //Try remove required items
    //    if(!RemoveRequiredItemsFromInventory(questID))
    //    {
    //        return;
    //    }
    //    //Remove quest from quest log
    //    QuestProgress quest = activateQuests.Find(q => q.QuestID == questID);
    //    if(quest != null)
    //    {
    //        handinQuestID.Add(questID);
    //        activateQuests.Remove(quest);
    //        questUI.UpdateQuestUI();
    //    }
    //}
    public void HandInQuest(string questID)
    {
        if (!RemoveRequiredItemsFromInventory(questID))
        {
            return;
        }
        QuestProgress quest = activateQuests.Find(q => q.QuestID == questID);

        if (quest != null)
        {
            handinQuestID.Add(questID);
            activateQuests.Remove(quest);
            questUI.UpdateQuestUI();
        }
    }

    public bool IsQuestHandedIn(string questID)
    {
        return handinQuestID.Contains(questID);
    }
    public bool RemoveRequiredItemsFromInventory(string questID)
    {
        QuestProgress quest = activateQuests.Find(q => q.QuestID == questID);
        if (quest == null) return false;

        Dictionary<int, int> requiredItems = new();

        foreach(QuestObjective objective in quest.objectives)
        {
            if(objective.type == ObjectiveType.CollectItem && int.TryParse(objective.objectiveID, out int itemID))
            {
                requiredItems[itemID] = objective.requiredAmount;
            }    
        }

        Dictionary<int, int> itemCounts = InventoryController.Instance.GetItemCounts();
        foreach(var item in requiredItems)
        {
            if(itemCounts.GetValueOrDefault(item.Key) < item.Value)
            {
                return false;
            }
        }
        foreach(var itemRequirement in requiredItems)
        {
            //RemoveItemsFromInventory
            InventoryController.Instance.RemoveItemsFromInventory(itemRequirement.Key, itemRequirement.Value);
        }
        return true;
    }
    public void LoadQuestProgress(List<QuestProgress> savedQuests)
>>>>>>> f9b029d237e098a213634af7a32cd4ed6f31b368
    {
        activateQuests = savedQuests ?? new();

        CheckInventoryForQuests();
    }

    private void OnDestroy()
    {
        if (Instance != this) return;

        SceneManager.sceneLoaded -= OnSceneLoaded;

        if (inventoryController != null)
        {
            inventoryController.OnInventoryChanged
                -= CheckInventoryForQuests;
        }

        Instance = null;
    }
}