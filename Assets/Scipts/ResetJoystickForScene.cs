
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
        // Don't reset while the player is still holding the joystick
        if (Input.touchCount > 0 || Input.GetMouseButton(0))
            return;

        if (joystick != null && EventSystem.current != null)
        {
            joystick.OnPointerUp(
                new PointerEventData(EventSystem.current)
            );
        }
    }
}
