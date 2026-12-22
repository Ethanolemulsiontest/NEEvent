using UnityEngine;
using System.Collections;

public class ChickenEggDrop : MonoBehaviour
{
    [Header("Egg Settings")]
    public GameObject eggPrefab;
    public float minDropTime = 20f;
    public float maxDropTime = 40f;

    [Header("Spawn Settings")]
    public Vector2 spawnOffset = new Vector2(0f, -0.2f);

    [Header("Egg Limit")]
    public int maxEggs = 2;

    private GameObject[] spawnedEggs;

    private void Start()
    {
        spawnedEggs = new GameObject[maxEggs];

        StartCoroutine(DropEggRoutine());
    }

    private IEnumerator DropEggRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(
                Random.Range(minDropTime, maxDropTime)
            );

            DropEgg();
        }
    }

    public void DropEgg()
    {
        if (eggPrefab == null) return;

        for (int i = 0; i < spawnedEggs.Length; i++)
        {
            if (spawnedEggs[i] == null)
            {
                Vector3 spawnPosition =
                    transform.position + (Vector3)spawnOffset;

                spawnedEggs[i] = Instantiate(
                    eggPrefab,
                    spawnPosition,
                    Quaternion.identity
                );

                return;
            }
        }
    }
}