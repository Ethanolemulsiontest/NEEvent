using UnityEngine;

public class DayNightManager : MonoBehaviour
{
    public static DayNightManager Instance;

    [Range(0f, 24f)]
    public float currentTime = 6f;

    public float dayDurationInMinutes = 20f;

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

    private void Update()
    {
        currentTime +=
            (24f / (dayDurationInMinutes * 60f))
            * Time.deltaTime;

        currentTime %= 24f;
    }

    public bool IsNight()
    {
        return currentTime >= 19f || currentTime < 6f;
    }
}
