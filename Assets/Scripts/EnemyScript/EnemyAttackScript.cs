using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyAttackScript : MonoBehaviour
{
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float speed = 10f;

    private Transform player;
    private EnemyPatrolScript patrolScript;
    private Rigidbody rb;
    private bool isChasing = false;
    private bool yLock = true;

    private void Start()
    {
        patrolScript = GetComponent<EnemyPatrolScript>();
        rb = GetComponent<Rigidbody>();
        FindPlayer();
    }

    private void Update()
    {
        if (player == null)
        {
            FindPlayer();
            if (player == null) return;
        }

        float distanceFromPlayer = Vector3.Distance(transform.position, player.position);

        if (!isChasing && distanceFromPlayer <= detectionRange)
        {
            isChasing = true;
            patrolScript.PatrolStop();
            Destroy(patrolScript);
            patrolScript = null;
        }
    }

    private void FixedUpdate()
    {
        if (isChasing && player != null)
        {
            ChasePlayer();
        }
    }

    private void FindPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    private void ChasePlayer()
    {
        Vector3 targetPosition = player.position;

        if (yLock)
        {
            targetPosition.y = rb.position.y;
        }

        transform.LookAt(targetPosition);

        Vector3 nextPosition = Vector3.MoveTowards(rb.position, targetPosition, speed * Time.fixedDeltaTime);
        rb.MovePosition(nextPosition);
    }
}
