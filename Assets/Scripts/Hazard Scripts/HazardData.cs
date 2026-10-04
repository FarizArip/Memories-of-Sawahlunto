using UnityEngine;

[CreateAssetMenu(
    fileName = "HazardData",
    menuName = "Game/Hazard Data"
)]
public class HazardData : ScriptableObject
{
    [Header("Basic Info")]
    public string hazardName;

    [Header("Prefab")]
    public GameObject hazardPrefab;

    [Header("Movement")]
    public float moveSpeed = 3f;

    public bool moveRight = true;
}