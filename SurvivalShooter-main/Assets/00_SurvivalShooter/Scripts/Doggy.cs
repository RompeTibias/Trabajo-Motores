using UnityEngine;
using UnityEngine.AI;

public class Doggy : MonoBehaviour
{
    public Transform player;
    public float followDistance = 2f;
    public float searchRadius = 20f;
    public float attackDistance = 1.5f;

    public int damage = 1;
    public float damageCooldown = 0.5f;
    private float nextDamageTime;

    private NavMeshAgent agent;
    private EnemyBehaviour currentTarget;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        currentTarget = FindClosestEnemy();

        if (currentTarget != null)
        {
            NavMeshHit navHit;
            if (NavMesh.SamplePosition(currentTarget.transform.position, out navHit, 5f, NavMesh.AllAreas))
            {
                agent.SetDestination(navHit.position);
            }

            float distance = Vector3.Distance(transform.position, currentTarget.transform.position);

            if (distance <= attackDistance && Time.time >= nextDamageTime)
            {
                currentTarget.GetDamaged(damage);
                nextDamageTime = Time.time + damageCooldown;
            }
        }
        else if (player != null)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, player.position);

            if (distanceToPlayer > followDistance)
            {
                NavMeshHit navHit;
                if (NavMesh.SamplePosition(player.position, out navHit, 5f, NavMesh.AllAreas))
                {
                    agent.SetDestination(navHit.position);
                }
            }
            else
            {
                agent.ResetPath();
            }
        }
    }

    EnemyBehaviour FindClosestEnemy()
    {
        EnemyBehaviour[] enemies = FindObjectsByType<EnemyBehaviour>(FindObjectsSortMode.None);

        EnemyBehaviour closestEnemy = null;
        float closestDistance = searchRadius;

        foreach (EnemyBehaviour enemy in enemies)
        {
            if (enemy == null) continue;

            float distance = Vector3.Distance(transform.position, enemy.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemy = enemy;
            }
        }

        return closestEnemy;
    }
}