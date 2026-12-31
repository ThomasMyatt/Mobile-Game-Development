using System.Collections.Generic;
using UnityEngine;

public class LevelGen : MonoBehaviour
{
    public GameObject platformPrefab;
    public Transform player;
    public Camera cam;

    
    public float minGap = 1.5f;
    public float maxGap = 2.5f;
    public float spawnAhead = 10f;
    public float destroyDistance = 10f;

    private float highestY;
    private float xRange = 2.5f;

    private List<GameObject> platforms = new List<GameObject>();

    void Start()
    {
        highestY = player.position.y;

        // Generate the first platforms
        while (highestY < player.position.y + spawnAhead)
        {
            SpawnPlatform();
        }
    }

    void Update()
    {
        float cameraTop = cam.transform.position.y
            + cam.orthographicSize;

        float cameraBottom = cam.transform.position.y
            - cam.orthographicSize;

        // Spawn platforms above the camera
        while (highestY < cameraTop + spawnAhead)
        {
            SpawnPlatform();
        }

        // Destroy platforms below the camera
        for (int i = platforms.Count - 1; i >= 0; i--)
        {
            if (platforms[i] == null)
            {
                platforms.RemoveAt(i);
                continue;
            }

            if (platforms[i].transform.position.y
                < cameraBottom - destroyDistance)
            {
                Destroy(platforms[i]);
                platforms.RemoveAt(i);
            }
        }
    }

    void SpawnPlatform()
    {
        float newY = highestY + Random.Range(minGap, maxGap);

        float newX = Random.Range(-xRange, xRange);

        Vector3 spawnPosition = new Vector3(
            newX,
            newY,
            0
        );

        GameObject newPlatform = Instantiate(
            platformPrefab,
            spawnPosition,
            Quaternion.identity
        );

        platforms.Add(newPlatform);

        highestY = newY;
    }

}
