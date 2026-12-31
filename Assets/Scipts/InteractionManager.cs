
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class InteractionManager : MonoBehaviour
{
    public static InteractionManager Instance;

    [Header("Player")]
    public Transform player;

    [Header("Interaction UI")]
    public UnityEngine.UI.Button interactButton;
    public Slider loadingBar;
    public TMP_Text interactionText;

    private List<QuestItemDropper> nearbyObjects =
        new List<QuestItemDropper>();

    private QuestItemDropper currentObject;
    private QuestItemDropper activeObject;

    private Coroutine interactionCoroutine;
    private bool isInteracting = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        interactButton.gameObject.SetActive(false);

        loadingBar.minValue = 0f;
        loadingBar.maxValue = 1f;
        loadingBar.value = 0f;
        loadingBar.interactable = false;
        loadingBar.gameObject.SetActive(false);

        interactButton.onClick.AddListener(Interact);
    }

    private void Update()
    {
        if (!isInteracting)
        {
            FindClosestObject();
        }
    }

    public void RegisterInteractable(QuestItemDropper obj)
    {
        if (!nearbyObjects.Contains(obj))
        {
            nearbyObjects.Add(obj);
        }
    }

    public void UnregisterInteractable(QuestItemDropper obj)
    {
        nearbyObjects.Remove(obj);

        if (isInteracting && activeObject == obj)
        {
            CancelInteraction();
        }
    }

    private void FindClosestObject()
    {
        currentObject = null;
        float closestDistance = Mathf.Infinity;

        nearbyObjects.RemoveAll(obj => obj == null);

        if (player == null)
        {
            interactButton.gameObject.SetActive(false);
            return;
        }

        foreach (QuestItemDropper obj in nearbyObjects)
        {
            if (!obj.CanInteract())
                continue;

            float distance = Vector2.Distance(
                player.position,
                obj.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                currentObject = obj;
            }
        }

        interactButton.gameObject.SetActive(
            currentObject != null
        );

        if (currentObject != null && interactionText != null)
        {
            interactionText.text =
                currentObject.interactionName;
        }
    }

    public void Interact()
    {
        if (currentObject == null || isInteracting)
            return;

        if (!currentObject.CanInteract())
            return;

        activeObject = currentObject;

        interactionCoroutine = StartCoroutine(
            InteractionRoutine(activeObject)
        );
    }

    private IEnumerator InteractionRoutine(
        QuestItemDropper obj)
    {
        isInteracting = true;

        interactButton.gameObject.SetActive(false);

        loadingBar.value = 0f;
        loadingBar.gameObject.SetActive(true);

        float elapsedTime = 0f;
        float duration = Mathf.Max(
            0.01f, obj.interactionDuration
        );

        while (elapsedTime < duration)
        {
            if (obj == null)
            {
                ResetUI();
                yield break;
            }

            elapsedTime += Time.deltaTime;

            loadingBar.value = Mathf.Clamp01(
                elapsedTime / duration
            );

            yield return null;
        }

        if (obj != null && obj.CanInteract())
        {
            obj.DropItems();
        }

        ResetUI();
    }

    public void CancelInteraction()
    {
        if (interactionCoroutine != null)
        {
            StopCoroutine(interactionCoroutine);
        }

        ResetUI();
    }

    private void ResetUI()
    {
        isInteracting = false;
        activeObject = null;
        interactionCoroutine = null;

        loadingBar.value = 0f;
        loadingBar.gameObject.SetActive(false);

        FindClosestObject();
    }

    private void OnDestroy()
    {
        if (interactButton != null)
        {
            interactButton.onClick.RemoveListener(Interact);
        }

        if (Instance == this)
        {
            Instance = null;
        }
    }
}
