using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Light2D))]
public class DayNightLightning : MonoBehaviour
{
    private Light2D globalLight;

    public Gradient lightColor;
    public AnimationCurve lightIntensity;

    private void Awake()
    {
        globalLight = GetComponent<Light2D>();
    }

    private void Start()
    {
        UpdateLighting();
    }

    private void LateUpdate()
    {
        UpdateLighting();
    }

    private void UpdateLighting()
    {
        if (DayNightManager.Instance == null)
            return;

        float time = DayNightManager.Instance.currentTime / 24f;

        globalLight.color = lightColor.Evaluate(time);
        globalLight.intensity = lightIntensity.Evaluate(time);
    }
}