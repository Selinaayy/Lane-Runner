using UnityEngine;

public class RunnerCameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 2.4f, -4.8f);
    public float lookAhead = 3.5f;
    public float lookHeight = 0.9f;
    public float followSmooth = 12f;

    private void Start()
    {
        SnapToTarget();
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSmooth * Time.deltaTime);

        Vector3 lookTarget = new Vector3(target.position.x, lookHeight, target.position.z + lookAhead);
        transform.LookAt(lookTarget);
    }

    public void SnapToTarget()
    {
        if (target == null)
        {
            return;
        }

        transform.position = target.position + offset;

        Vector3 lookTarget = new Vector3(target.position.x, lookHeight, target.position.z + lookAhead);
        transform.LookAt(lookTarget);
    }
}
