using UnityEngine;
using System.Collections;

public class SpawnManager : MonoBehaviour
{
    public static string nextSpawnPoint;

    IEnumerator Start()
    {
        yield return null;

        Debug.Log("SpawnManager started");
        Debug.Log("Requested spawn point: " + nextSpawnPoint);

        if (string.IsNullOrEmpty(nextSpawnPoint))
        {
            Debug.LogWarning("No spawn point requested");
            yield break;
        }

        GameObject spawnPoint = GameObject.Find(nextSpawnPoint);
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (spawnPoint == null)
        {
            Debug.LogError("Spawn point not found: " + nextSpawnPoint);
            yield break;
        }

        if (player == null)
        {
            Debug.LogError("Player not found");
            yield break;
        }

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.position = spawnPoint.transform.position;
        }

        player.transform.position = spawnPoint.transform.position;

        Physics2D.SyncTransforms();

        Debug.Log("Successfully spawned at: " + nextSpawnPoint);
        Debug.Log("Player position: " + player.transform.position);

        nextSpawnPoint = null;
    }
}