using System.Collections.Generic;
using UnityEngine;

public class HazardSpawner : MonoBehaviour
{
    [Header("Hazard Data")]
    [SerializeField] private HazardData[] hazards;

    [Header("Spawn Area")]
    [SerializeField] private Transform leftSpawnPoint;
    [SerializeField] private Transform rightSpawnPoint;

    [Header("Movement Area")]
    [SerializeField] private Transform leftMovementPoint;
    [SerializeField] private Transform rightMovementPoint;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 2f;

    private float spawnTimer;
    private bool isSpawning = false;

    private readonly List<GameObject> spawnedHazards = new List<GameObject>();

    private void Update()
    {
        if (!isSpawning)
            return;

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            SpawnHazard();
            spawnTimer = 0f;
        }
    }

    public void StartSpawning()
    {
        isSpawning = true;
        spawnTimer = 0f;
    }

    public void StopSpawning()
    {
        isSpawning = false;
        spawnTimer = 0f;
    }

    public void ClearActiveHazards()
    {
        for (int i = spawnedHazards.Count - 1; i >= 0; i--)
        {
            if (spawnedHazards[i] != null)
            {
                Destroy(spawnedHazards[i]);
            }
        }

        spawnedHazards.Clear();
    }

    private void SpawnHazard()
    {
        if (hazards == null || hazards.Length == 0)
            return;

        HazardData selectedHazard =
            hazards[Random.Range(0, hazards.Length)];

        if (selectedHazard == null ||
            selectedHazard.hazardPrefab == null)
        {
            return;
        }

        Transform spawnPoint;

        if (selectedHazard.moveRight)
        {
            spawnPoint = leftSpawnPoint;
        }
        else
        {
            spawnPoint = rightSpawnPoint;
        }

        if (spawnPoint == null)
            return;

        GameObject newHazard = Instantiate(
            selectedHazard.hazardPrefab,
            spawnPoint.position,
            Quaternion.identity
        );

        spawnedHazards.Add(newHazard);

        Hazard hazard = newHazard.GetComponent<Hazard>();

        if (hazard != null)
        {
            hazard.Initialize(selectedHazard);
        }

        HazardMover mover = newHazard.GetComponent<HazardMover>();

        if (mover != null)
        {
            mover.Initialize(
                leftMovementPoint,
                rightMovementPoint
            );
        }
    }
}