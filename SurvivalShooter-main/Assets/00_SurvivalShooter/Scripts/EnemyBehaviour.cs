using UnityEngine;
using UnityEngine.AI;

public class EnemyBehaviour : MonoBehaviour
{
    public GameObject target;
    [HideInInspector] public NavMeshAgent agent;

    [Header("Vida enemigo")]
    public int life = 100;

    [Header("Ataque")]
    public int damage = 10;
    public float attackDistance = 2f;
    public float damageCooldown = 1f;
    private float nextDamageTime;

    [Header("Recompensa")]
    public int xpReward = 50;


    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (target == null) return;

        NavMeshHit navHit;
        if (NavMesh.SamplePosition(target.transform.position, out navHit, 5f, NavMesh.AllAreas))
        {
            agent.SetDestination(navHit.position);
        }

        float distance = Vector3.Distance(transform.position, target.transform.position);

        if (distance <= attackDistance && Time.time >= nextDamageTime)
        {
            PlayerBehaviour player = target.GetComponent<PlayerBehaviour>();
            if (player != null)
            {
                player.TakeDamage(damage);
                nextDamageTime = Time.time + damageCooldown;
            }
        }
    }

    public void GetDamaged(int damageAmount)
    {
        life -= damageAmount;

        if (life <= 0)
        {
            PlayerBehaviour player = target.GetComponent<PlayerBehaviour>();
            if (player != null)
            {
                player.GainXP(xpReward);
            }

            Destroy(gameObject);
        }
    }
}