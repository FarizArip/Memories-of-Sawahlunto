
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
    [Min(0.1f)]
    [SerializeField] private float spawnInterval = 2.5f;

    private float spawnTimer;
    private bool isSpawning;

    private GameObject lastSpawnedPrefab;

    private readonly List<GameObject> spawnedHazards =
        new List<GameObject>();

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
        lastSpawnedPrefab = null;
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
                Destroy(spawnedHazards[i]);
        }

        spawnedHazards.Clear();
        lastSpawnedPrefab = null;
    }

    private void SpawnHazard()
    {
        RemoveDestroyedReferences();

        if (hazards == null || hazards.Length == 0)
            return;

        List<HazardData> candidates = new List<HazardData>();

        // Pilih hanya hazard yang jenisnya belum aktif.
        foreach (HazardData data in hazards)
        {
            if (data == null || data.hazardPrefab == null)
                continue;

            if (IsPrefabAlreadyActive(data.hazardPrefab))
                continue;

            candidates.Add(data);
        }

        if (candidates.Count == 0)
            return;

        // Jika memungkinkan, hindari jenis yang sama dengan
        // hazard yang terakhir berhasil di-spawn.
        List<HazardData> differentCandidates =
            new List<HazardData>();

        foreach (HazardData data in candidates)
        {
            if (data.hazardPrefab != lastSpawnedPrefab)
                differentCandidates.Add(data);
        }

        if (differentCandidates.Count > 0)
            candidates = differentCandidates;

        HazardData selectedHazard =
            candidates[Random.Range(0, candidates.Count)];

        // Tentukan arah secara acak untuk setiap hazard.
        bool moveRight = Random.value < 0.5f;

        Transform spawnPoint = moveRight
            ? leftSpawnPoint
            : rightSpawnPoint;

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
            hazard.Initialize(selectedHazard);

        HazardMover mover = newHazard.GetComponent<HazardMover>();

        if (mover != null)
        {
            mover.Initialize(
                leftMovementPoint,
                rightMovementPoint,
                moveRight
            );
        }

        lastSpawnedPrefab = selectedHazard.hazardPrefab;
    }

    private bool IsPrefabAlreadyActive(GameObject prefab)
    {
        foreach (GameObject spawned in spawnedHazards)
        {
            if (spawned == null)
                continue;

            Hazard existingHazard = spawned.GetComponent<Hazard>();

            if (existingHazard == null || existingHazard.Data == null)
                continue;

            if (existingHazard.Data.hazardPrefab == prefab)
                return true;
        }

        return false;
    }

    private void RemoveDestroyedReferences()
    {
        for (int i = spawnedHazards.Count - 1; i >= 0; i--)
        {
            if (spawnedHazards[i] == null)
                spawnedHazards.RemoveAt(i);
        }
    }
}
