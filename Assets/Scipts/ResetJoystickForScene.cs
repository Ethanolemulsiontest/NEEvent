
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class ResetJoystickOnSceneLoad : MonoBehaviour
{
    private Joystick joystick;

    private void Awake()
    {
        joystick = GetComponent<Joystick>();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (joystick != null && EventSystem.current != null)
        {
            joystick.OnPointerUp(
                new PointerEventData(EventSystem.current)
            );
        }
    }
}
