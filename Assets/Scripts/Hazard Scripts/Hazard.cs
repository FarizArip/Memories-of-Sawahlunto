using UnityEngine;

public class Hazard : MonoBehaviour
{
    private HazardData hazardData;

    public HazardData Data => hazardData;

    public void Initialize(HazardData data)
    {
        hazardData = data;
    }
}