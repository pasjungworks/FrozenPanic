using UnityEngine;
using UnityEngine.AI;

public class BaseEnemy : DamageAbleObj
{
    private NavMeshAgent agent;

    private Transform target;
    private Transform playerT;

    [Header("Enemy Setting")]
    public float seeRange = 10f;
    public float atkRange = 2f;
    public float speed = 5f;

    private bool isAttack = false;
    public float WarmthAmount = 50f;
    private float atkRate = 1f;
    private float atkTimer = 0;
    
    public GameObject player;

    [Header("Enemy Behavior")]
    public bool isReturnToOrigin = false;
    private Transform originPos;

    public bool isPatrol = false;
    public Transform[] waypoints;
    private int currentWaypointIndex = 0;

    [Header("ATK SFX")]
    public AudioClip audioClip;
    public AudioSource audioSourceH;


    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        playerT = GameObject.FindGameObjectWithTag("Player").transform;
        originPos = new GameObject($"{name}_Origin").transform;
        originPos.position = transform.position;

        agent.speed = speed;
    }

    void Update()
    {
        if (target != null)
        {
            isAttack = false;
            agent.isStopped = false;
            agent.SetDestination(target.position);
        }
        else
        {
            agent.isStopped = true;
        }

        float distance = Vector3.Distance(transform.position, playerT.position);

        if(distance < atkRange)
        {
            target = null;
            isAttack = true;
        }
        else if(distance < seeRange)
        {
            target = playerT;
        }
        else
        {
            if(isReturnToOrigin)
            {
                target = originPos;
            }
            else if (isPatrol)
            {
                if(waypoints.Length > 0)
                {
                    target = waypoints[currentWaypointIndex];
                    float waypointDistance = Vector3.Distance(transform.position, target.position);
                    if(waypointDistance < 0.5f)
                    {
                        currentWaypointIndex++;
                        if(currentWaypointIndex >= waypoints.Length)
                        {
                            currentWaypointIndex = 0;
                        }
                    }
                }
            }
            else
            {
                target = null;
            }
        }

        if (isAttack)
        {
            atkTimer -= Time.deltaTime;
            if(atkTimer <= 0f)
            {
                PlayerInteracter p = player.GetComponent<PlayerInteracter>();
                p.WarmDown(WarmthAmount);
                Debug.Log("Attack the player");
                atkTimer = 1f / atkRate;

                audioSourceH.PlayOneShot(audioClip);
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, seeRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, atkRange);
    }
}
