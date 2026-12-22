using UnityEngine;
using TMPro;
using UIButton = UnityEngine.UI.Button;

public class NoticeBoardUI : MonoBehaviour
{
    [Header("References")]
    public NoticeBoardManager noticeBoard;
    public GameObject noticeBoardPanel;

    [Header("Role Buttons")]
    public UIButton foodGathererButton;
    public UIButton craftsmanButton;
    public UIButton medicButton;

    [Header("Quest Slots")]
    public GameObject[] questSlots;
    public TMP_Text[] questNames;
    public UIButton[] acceptButtons;
    public TMP_Text[] acceptButtonTexts;

    [Header("Status")]
    public TMP_Text roleText;
    public TMP_Text questCountText;

    private void Start()
    {
        noticeBoardPanel.SetActive(false);
    }

    public void OpenNoticeBoard()
    {
        noticeBoardPanel.SetActive(true);

        RefreshUI();
    }

    public void CloseNoticeBoard()
    {
        noticeBoardPanel.SetActive(false);
    }

    public void SelectFoodGatherer()
    {
        noticeBoard.SelectRole(
            NoticeBoardManager.Role.FoodGatherer
        );

        RefreshUI();
    }

    public void SelectCraftsman()
    {
        noticeBoard.SelectRole(
            NoticeBoardManager.Role.Craftsman
        );

        RefreshUI();
    }

    public void SelectMedic()
    {
        noticeBoard.SelectRole(
            NoticeBoardManager.Role.Medic
        );

        RefreshUI();
    }

    public void RefreshUI()
    {
        int accepted = noticeBoard.GetAcceptedCount();

        // Update accepted quest count
        questCountText.text =
            accepted + "/" + noticeBoard.maxDailyQuests;

        // Update selected role
        roleText.text =
            NoticeBoardManager.selectedRole.ToString();

        // Lock role selection after accepting a quest
        bool canChangeRole = accepted == 0;

        foodGathererButton.interactable = canChangeRole;
        craftsmanButton.interactable = canChangeRole;
        medicButton.interactable = canChangeRole;

        // Update all quest slots
        for (int i = 0; i < questSlots.Length; i++)
        {
            if (i >= NoticeBoardManager.availableQuests.Count)
            {
                questSlots[i].SetActive(false);
                continue;
            }

            questSlots[i].SetActive(true);

            Quest quest =
                NoticeBoardManager.availableQuests[i];

            questNames[i].text = quest.name;

            bool alreadyAccepted =
                noticeBoard.IsQuestAccepted(quest);

            // Update button text
            acceptButtonTexts[i].text =
                alreadyAccepted ? "Accepted" : "Accept";

            // Disable button if accepted or limit reached
            acceptButtons[i].interactable =
                !alreadyAccepted &&
                accepted < noticeBoard.maxDailyQuests;

            // Remove previous button listeners
            acceptButtons[i].onClick.RemoveAllListeners();

            // Assign quest acceptance function
            acceptButtons[i].onClick.AddListener(() =>
            {
                noticeBoard.AcceptQuest(quest);

                RefreshUI();
            });
        }
    }

    public void ResetBoard()
    {
        noticeBoard.ResetDailyQuests();

        RefreshUI();
    }
}