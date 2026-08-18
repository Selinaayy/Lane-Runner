using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class RunnerObstacle : MonoBehaviour
{
    private Transform playerTransform;
    private bool dodgeRegistered;

    private void Start()
    {
        RunnerPlayer player = Object.FindObjectOfType<RunnerPlayer>();
        playerTransform = player != null ? player.transform : null;
    }

    private void Update()
    {
        if (RunnerGameManager.Instance == null || !RunnerGameManager.Instance.IsPlaying || RunnerGameManager.Instance.IsGameOver)
        {
            return;
        }

        float speed = RunnerGameManager.Instance.ScrollSpeed;
        transform.position += Vector3.back * speed * Time.deltaTime;

        float playerZ = playerTransform != null ? playerTransform.position.z : 0f;

        if (!dodgeRegistered && transform.position.z < playerZ - 0.8f)
        {
            dodgeRegistered = true;
            RunnerGameManager.Instance.RegisterDodge();
        }

        if (transform.position.z < playerZ - 12f)
        {
            Destroy(gameObject);
        }
    }
}
