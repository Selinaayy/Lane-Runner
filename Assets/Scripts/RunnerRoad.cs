using UnityEngine;

public class RunnerRoad : MonoBehaviour
{
    private void Awake()
    {
        RunnerBootstrap.RefreshRoadMaterials();
    }
}
