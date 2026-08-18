using UnityEngine;

public class RunnerCarBillboard : MonoBehaviour
{
    private void LateUpdate()
    {
        Camera camera = Camera.main;
        if (camera == null)
        {
            return;
        }

        transform.rotation = camera.transform.rotation;
    }
}
