using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class EnemyPatrolScript : MonoBehaviour
{
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float idleTime = 1f;
    [SerializeField] private int currentPatrolPoint = 0;
    private bool yLock = true;

    private Transform target;
    private Coroutine patrol;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        PatrolStart();
    }

    public void PatrolStart()
    {
        if (patrol == null && waypoints != null && waypoints.Length > 0 && waypoints[0] != null)
        {
            patrol = StartCoroutine(PatrolRoutine());
        }
    }

    public void PatrolStop()
    {
        if (patrol != null)
        {
            StopCoroutine(patrol);
            patrol = null;
        }
    }

    IEnumerator PatrolRoutine()
    {
        WaitForFixedUpdate waitFixed = new WaitForFixedUpdate();

        while (true)
        {
            target = waypoints[currentPatrolPoint];
            if (target == null)
            {
                currentPatrolPoint = (currentPatrolPoint + 1) % waypoints.Length;
                yield return null;
                continue;
            }

            Vector3 targetPos = target.position;
            if (yLock)
            {
                targetPos.y = rb.position.y;
            }

            while (Vector3.Distance(rb.position, targetPos) > 0.15f)
            {
                if (yLock)
                {
                    targetPos.y = rb.position.y;
                }

                transform.LookAt(targetPos);
                Vector3 nextPos = Vector3.MoveTowards(rb.position, targetPos, speed * Time.fixedDeltaTime);
                rb.MovePosition(nextPos);
                yield return waitFixed;
            }

            rb.MovePosition(targetPos);
            yield return new WaitForSeconds(idleTime);
            currentPatrolPoint = (currentPatrolPoint + 1) % waypoints.Length;
        }
    }
}
