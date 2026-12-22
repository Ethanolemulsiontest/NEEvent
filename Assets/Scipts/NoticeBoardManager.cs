using UnityEngine;
using System.Collections.Generic;

public class NoticeBoardManager : MonoBehaviour
{
    public enum Role
    {
        None,
        FoodGatherer,
        Craftsman,
        Medic
    }

    [Header("Quest Pools")]
    public List<Quest> foodGathererQuests;
    public List<Quest> craftsmanQuests;
    public List<Quest> medicQuests;

    [Header("Daily Settings")]
    public int questsDisplayed = 4;
    public int maxDailyQuests = 3;

    public static Role selectedRole = Role.None;

    public static List<Quest> availableQuests = new();
    public static List<string> acceptedQuestIDs = new();

    private static Dictionary<Role, List<Quest>> dailyPools
        = new();

    public bool SelectRole(Role role)
    {
        // Cannot change role after accepting a quest
        if (acceptedQuestIDs.Count > 0 &&
            selectedRole != role)
        {
            return false;
        }

        selectedRole = role;

        // Generate quests only once per role per day
        if (!dailyPools.ContainsKey(role))
        {
            GenerateQuests();
        }

        availableQuests = dailyPools[role];

        return true;
    }

    private void GenerateQuests()
    {
        List<Quest> pool = new();

        switch (selectedRole)
        {
            case Role.FoodGatherer:
                pool.AddRange(foodGathererQuests);
                break;

            case Role.Craftsman:
                pool.AddRange(craftsmanQuests);
                break;

            case Role.Medic:
                pool.AddRange(medicQuests);
                break;
        }

        List<Quest> generatedQuests = new();

        pool.RemoveAll(q => q == null);

        while (generatedQuests.Count < questsDisplayed &&
               pool.Count > 0)
        {
            int index = Random.Range(0, pool.Count);

            Quest quest = pool[index];

            generatedQuests.Add(quest);

            pool.RemoveAll(q => q.questID == quest.questID);
        }

        dailyPools[selectedRole] = generatedQuests;
    }

    public bool AcceptQuest(Quest quest)
    {
        if (quest == null)
            return false;

        if (!availableQuests.Contains(quest))
            return false;

        if (acceptedQuestIDs.Count >= maxDailyQuests)
            return false;

        if (acceptedQuestIDs.Contains(quest.questID))
            return false;

        if (QuestController.Instance == null)
            return false;

        if (QuestController.Instance.IsQuestActive(
            quest.questID))
            return false;

        QuestController.Instance.AcceptQuest(quest);

        if (!QuestController.Instance.IsQuestActive(
            quest.questID))
            return false;

        acceptedQuestIDs.Add(quest.questID);

        return true;
    }

    public bool IsQuestAccepted(Quest quest)
    {
        return acceptedQuestIDs.Contains(quest.questID);
    }

    public int GetAcceptedCount()
    {
        return acceptedQuestIDs.Count;
    }

    public void ResetDailyQuests()
    {
        selectedRole = Role.None;

        availableQuests.Clear();
        acceptedQuestIDs.Clear();
        dailyPools.Clear();

        Debug.Log("Noticeboard daily quests reset.");
    }

    public static void ResetSession()
    {
        selectedRole = Role.None;

        availableQuests.Clear();
        acceptedQuestIDs.Clear();
        dailyPools.Clear();
    }
}