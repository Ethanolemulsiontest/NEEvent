using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("Score Settings")]
    public int maxScore = 10000;
    public float secondsPerDay = 420f;
    public int graceDays = 3;
    public int deductionPerDay = 2000;

    [Header("Current Status")]
    public float elapsedTime;
    public int currentScore;
    public bool scoringStopped;

    [Header("UI (Optional)")]
    public TMP_Text scoreText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        currentScore = maxScore;
    }

    private void Update()
    {
        if (scoringStopped) return;

        elapsedTime += Time.deltaTime;

        CalculateScore();
    }

    private void CalculateScore()
    {
        float gracePeriod = secondsPerDay * graceDays;

        float overtime = Mathf.Max(
            0f, elapsedTime - gracePeriod
        );

        float deduction =
            (overtime / secondsPerDay) * deductionPerDay;

        currentScore = Mathf.Max(
            0, Mathf.RoundToInt(maxScore - deduction)
        );

        if (scoreText != null)
        {
            scoreText.text = "Score: " + currentScore;
        }
    }

    public void StopScoring()
    {
        scoringStopped = true;

        Debug.Log("Final Score: " + currentScore);
    }

    public int GetScore()
    {
        return currentScore;
    }

    public float GetElapsedDays()
    {
        return elapsedTime / secondsPerDay;
    }
}