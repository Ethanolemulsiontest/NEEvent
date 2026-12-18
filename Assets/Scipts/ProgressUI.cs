using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ProgressUI : MonoBehaviour
{
    public Slider progressBar;
    public TMP_Text progressText;

    private void Start()
    {
        ProgressManager.Instance.OnProgressChanged += UpdateProgressUI;

        UpdateProgressUI();
    }

    private void UpdateProgressUI()
    {
        ProgressManager manager = ProgressManager.Instance;

        progressBar.maxValue = manager.maxProgress;
        progressBar.value = manager.currentProgress;

        progressText.text =
            $"{manager.currentProgress}/{manager.maxProgress}";
    }

    private void OnDestroy()
    {
        if (ProgressManager.Instance != null)
        {
            ProgressManager.Instance.OnProgressChanged -= UpdateProgressUI;
        }
    }
}