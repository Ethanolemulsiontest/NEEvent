
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Collections;

public class QuestController : MonoBehaviour
{
    public static QuestController Instance { get; private set; }

    public List<QuestProgress> activateQuests = new();
    public List<string> handinQuestID = new();

    private QuestUI questUI;
    private InventoryController subscribedInventory;

    //Ethan added
    public PlayerRole selectedDailyRole;
    public int dailyQuestCount;
    public bool hasSelectedRole;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        RefreshSceneReferences();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RefreshSceneReferences();
    }

    private void RefreshSceneReferences()
    {
        questUI = FindAnyObjectByType<QuestUI>();

        if (subscribedInventory != null)
        {
            subscribedInventory.OnInventoryChanged -= CheckInventoryForQuests;
        }

        subscribedInventory = InventoryController.Instance;

        if (subscribedInventory != null)
        {
            subscribedInventory.OnInventoryChanged += CheckInventoryForQuests;
        }

        CheckInventoryForQuests();
    }

    private void OnDestroy()
    {
        if (Instance != this) return;

        SceneManager.sceneLoaded -= OnSceneLoaded;

        if (subscribedInventory != null)
        {
            subscribedInventory.OnInventoryChanged -= CheckInventoryForQuests;
        }

        Instance = null;
    }

    private void UpdateQuestUI()
    {
        if (questUI != null)
        {
            questUI.UpdateQuestUI();
        }
    }

    public void AcceptQuest(Quest quest, QuestSource source = QuestSource.NPC)
    {
        if (IsQuestActive(quest.questID)) return;

        activateQuests.Add(new QuestProgress(quest, source));

        CheckInventoryForQuests();
        UpdateQuestUI();
    }

    public bool IsQuestActive(string questID)
    {
        return activateQuests.Exists(q => q.QuestID == questID);
    }

    public void CheckInventoryForQuests()
    {
        if (InventoryController.Instance == null)
        {
            UpdateQuestUI();
            return;
        }

        Dictionary<int, int> itemCounts =
            InventoryController.Instance.GetItemCounts();

        foreach (QuestProgress quest in activateQuests)
        {
            foreach (QuestObjective questObjective in quest.objectives)
            {
                if (questObjective.type != ObjectiveType.CollectItem)
                    continue;

                if (!int.TryParse(questObjective.objectiveID, out int itemID))
                    continue;

                int newAmount = itemCounts.TryGetValue(itemID, out int count)
                    ? Mathf.Min(count, questObjective.requiredAmount)
                    : 0;

                if (questObjective.currentAmount != newAmount)
                {
                    questObjective.currentAmount = newAmount;
                }
            }
        }

        UpdateQuestUI();
    }

    public bool IsQuestCompleted(string questID)
    {
        QuestProgress quest =
            activateQuests.Find(q => q.QuestID == questID);

        return quest != null &&
            quest.objectives.TrueForAll(o => o.IsCompleted);
    }

    public void HandInQuest(string questID)
    {
        if (!RemoveRequiredItemsFromInventory(questID))
        {
            return;
        }

        QuestProgress quest =
            activateQuests.Find(q => q.QuestID == questID);

        if (quest != null)
        {
            handinQuestID.Add(questID);
            activateQuests.Remove(quest);
            UpdateQuestUI();
        }
    }

    public bool IsQuestHandedIn(string questID)
    {
        return handinQuestID.Contains(questID);
    }

    public bool RemoveRequiredItemsFromInventory(string questID)
    {
        QuestProgress quest =
            activateQuests.Find(q => q.QuestID == questID);

        if (quest == null) return false;
        if (InventoryController.Instance == null) return false;

        Dictionary<int, int> requiredItems = new();

        foreach (QuestObjective objective in quest.objectives)
        {
            if (objective.type == ObjectiveType.CollectItem &&
                int.TryParse(objective.objectiveID, out int itemID))
            {
                requiredItems[itemID] = objective.requiredAmount;
            }
        }

        Dictionary<int, int> itemCounts =
            InventoryController.Instance.GetItemCounts();

        foreach (var item in requiredItems)
        {
            if (itemCounts.GetValueOrDefault(item.Key) < item.Value)
            {
                return false;
            }
        }

        foreach (var itemRequirement in requiredItems)
        {
            InventoryController.Instance.RemoveItemsFromInventory(
                itemRequirement.Key,
                itemRequirement.Value
            );
        }

        return true;
    }

    public void LoadQuestProgress(List<QuestProgress> savedQuests)
    {
        activateQuests = savedQuests ?? new();

        CheckInventoryForQuests();
        UpdateQuestUI();
    }
}
