using UnityEngine;
using System;

public class ProgressManager : MonoBehaviour
{
    public static ProgressManager Instance { get; private set; }

    public int currentProgress = 0;
    public int maxProgress = 100;

    public event Action OnProgressChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddProgress(int amount)
    {
        currentProgress = Mathf.Clamp(
            currentProgress + amount,
            0,
            maxProgress
        );

        OnProgressChanged?.Invoke();
    }
}