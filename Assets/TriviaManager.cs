
using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class TriviaManager : MonoBehaviour
{
    [Header("Question UI")]
    public TMP_Text questionText;
    public TMP_Text feedbackText;
    public UnityEngine.UI.Button[] answerButtons;
    public TMP_Text[] answerTexts;

    private List<string[]> questions = new List<string[]>();
    private int lastQuestionIndex = -1;
    private bool hasAnswered = false;

    private void Awake()
    {
        LoadQuestions();
        SetupAnswerButtons();
    }

    private void OnEnable()
    {
        if (questions.Count > 0)
            ShowRandomQuestion();
    }

    private void LoadQuestions()
    {
        TextAsset csvFile = Resources.Load<TextAsset>("TriviaQuestions");

        if (csvFile == null)
        {
            Debug.LogError("TriviaQuestions.csv not found in Assets/Resources!");
            return;
        }

        List<List<string>> rows = ParseCSV(csvFile.text);

        // Skip the header row.
        for (int i = 1; i < rows.Count; i++)
        {
            if (rows[i].Count < 7)
            {
                Debug.LogWarning("Skipping invalid trivia row: " + i);
                continue;
            }

            questions.Add(new string[]
            {
                rows[i][0].Trim(),
                rows[i][1].Trim(),
                rows[i][2].Trim(),
                rows[i][3].Trim(),
                rows[i][4].Trim(),
                rows[i][5].Trim(),
                rows[i][6].Trim().ToUpper()
            });
        }

        Debug.Log("Loaded " + questions.Count + " trivia questions.");
    }

    private List<List<string>> ParseCSV(string text)
    {
        List<List<string>> rows = new List<List<string>>();
        List<string> row = new List<string>();
        string field = "";
        bool insideQuotes = false;

        text = text.TrimStart('\uFEFF');

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            if (c == '"')
            {
                if (insideQuotes && i + 1 < text.Length && text[i + 1] == '"')
                {
                    field += '"';
                    i++;
                }
                else
                {
                    insideQuotes = !insideQuotes;
                }
            }
            else if (c == ',' && !insideQuotes)
            {
                row.Add(field);
                field = "";
            }
            else if ((c == '\n' || c == '\r') && !insideQuotes)
            {
                if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
                    i++;

                row.Add(field);
                field = "";

                if (row.Count > 1 || !string.IsNullOrWhiteSpace(row[0]))
                    rows.Add(row);

                row = new List<string>();
            }
            else
            {
                field += c;
            }
        }

        row.Add(field);

        if (row.Count > 1 || !string.IsNullOrWhiteSpace(row[0]))
            rows.Add(row);

        return rows;
    }

    private void SetupAnswerButtons()
    {
        for (int i = 0; i < answerButtons.Length; i++)
        {
            int answerIndex = i;

            answerButtons[i].onClick.RemoveAllListeners();

            answerButtons[i].onClick.AddListener(() =>
            {
                CheckAnswer(answerIndex);
            });
        }
    }

    public void ShowRandomQuestion()
    {
        if (questions.Count == 0)
        {
            Debug.LogError("No trivia questions loaded!");
            return;
        }

        int randomIndex;

        do
        {
            randomIndex = Random.Range(0, questions.Count);
        }
        while (questions.Count > 1 && randomIndex == lastQuestionIndex);

        lastQuestionIndex = randomIndex;

        string[] question = questions[randomIndex];

        questionText.gameObject.SetActive(true);
        feedbackText.gameObject.SetActive(false);

        questionText.text = question[1];
        for (int i = 0; i < 4; i++)
        {
            answerTexts[i].text = question[i + 2];
            answerButtons[i].interactable = true;
        }

        hasAnswered = false;

        Debug.Log("Showing trivia question ID: " + question[0]);
    }

    private void CheckAnswer(int answerIndex)
    {
        if (hasAnswered)
            return;

        hasAnswered = true;

        string correctAnswer = questions[lastQuestionIndex][6];
        string selectedAnswer = ((char)('A' + answerIndex)).ToString();

        questionText.gameObject.SetActive(false);
        feedbackText.gameObject.SetActive(true);

        if (selectedAnswer == correctAnswer)
        {
            CurrencyController.Instance.AddGold(5);

            feedbackText.text = "Correct! You earned 5 Gold!";
            feedbackText.color = Color.green;
        }
        else
        {
            feedbackText.text = "Wrong answer! Correct answer: " + correctAnswer;
            feedbackText.color = Color.red;
        }

        foreach (UnityEngine.UI.Button button in answerButtons)
        {
            button.interactable = false;
        }
    }
}
