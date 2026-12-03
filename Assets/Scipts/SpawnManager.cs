using UnityEngine;
using System.Collections;

public class SpawnManager : MonoBehaviour
{
    public static string nextSpawnPoint;

    IEnumerator Start()
    {
        yield return null;

        if (string.IsNullOrEmpty(nextSpawnPoint))
            yield break;

        GameObject spawnPoint = GameObject.Find(nextSpawnPoint);
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (spawnPoint != null && player != null)
        {
            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.position = spawnPoint.transform.position;
            }

            player.transform.position = spawnPoint.transform.position;

            Physics2D.SyncTransforms();

            Debug.Log("Spawned at: " + player.transform.position);

            nextSpawnPoint = null;
        }
    }
}