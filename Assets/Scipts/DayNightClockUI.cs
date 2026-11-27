using UnityEngine;
using TMPro;

public class DayNightClockUI : MonoBehaviour
{
    public TMP_Text clockText;

    private void Update()
    {
        if (DayNightManager.Instance == null)
            return;

        float time = DayNightManager.Instance.currentTime;

        int hours = Mathf.FloorToInt(time);
        int minutes = Mathf.FloorToInt((time - hours) * 60);

        string period = hours >= 12 ? "PM" : "AM";

        int displayHours = hours % 12;

        if (displayHours == 0)
            displayHours = 12;

        clockText.text =
            $"{displayHours:00}:{minutes:00} {period}";
    }
}