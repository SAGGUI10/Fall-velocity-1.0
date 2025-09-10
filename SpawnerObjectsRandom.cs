using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerObjectsRandom : MonoBehaviour


{
    public GameObject objectToSpawn;
    public float spawnTime = 2f;
    public float spawnRadius = 5f;
    public float coordinateY = 0;
    private GameObject currentObject;

    void Start()
    {
        SpawnObject();
    }

    void Update()
    {
        if (currentObject == null)
        {
            SpawnObject();
        }
    }

    void SpawnObject()
    {
        Vector3 randomPosition = transform.position + Random.insideUnitSphere * spawnRadius;
        randomPosition.y = coordinateY; // Assuming objects spawn at ground level

        currentObject = Instantiate(objectToSpawn, randomPosition, Quaternion.identity);
        Invoke("SpawnObject", spawnTime);
    }
}










