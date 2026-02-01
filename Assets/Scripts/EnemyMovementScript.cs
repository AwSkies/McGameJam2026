using System.Security.Permissions;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAIScript : Hittable 
{
    [Header ("Speed")]
    [SerializeField] private float walkingSpeed = 3;
    [SerializeField] private float chasingSpeed = 10;
    bool isChasing;

    [Header("References")]
    [SerializeField] private NavMeshAgent navMeshAgent;
    [SerializeField] private Transform playerTransform;

    [Header("References")]
    [SerializeField] private LayerMask terrainLayer;
    [SerializeField] private LayerMask playerLayerMask;

    [Header("Patrol Settings")]
    [SerializeField] private float patrolRadious = 10f;
    private Vector3 currentPatrolPoint;
    private bool hasPatrolPoint;

    [Header("Detection Ranges")]
    [SerializeField] private float visionRange = 20f;
    [SerializeField] private float engagementRange = 5f;

    private bool isPlayerVisible;
    private bool isPlayerInRange;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        DetectPlayer();
        UpdateBehaviourState();
    }

    void Awake()
    {
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.Find("Player");
            if (playerObj != null)
            {
                playerTransform = playerObj.transform;
            }
        }

        if (navMeshAgent == null)
        {
            navMeshAgent = GetComponent<NavMeshAgent>();
        }
    }
    public override void Hit(float knockback, Vector3 direction)
    {
        base.Hit(knockback, direction);
        // TODO: stop ai tracking:w

    }

    private void DetectPlayer()
    {
        isPlayerVisible = Physics.CheckSphere(transform.position, visionRange, playerLayerMask);
        isPlayerInRange = Physics.CheckSphere(transform.position, engagementRange, playerLayerMask);
    }

    private void FindPatrolPoint()
    {
        float randomX = Random.Range(-patrolRadious, patrolRadious);
        float randomZ = Random.Range(-patrolRadious, patrolRadious);

        Vector3 potentialPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

        if (Physics.Raycast(potentialPoint, -transform.up, 2f, terrainLayer))
        {
            currentPatrolPoint = potentialPoint;
            hasPatrolPoint = true;
        }
    }

    private void Patrol()
    {
        if (isChasing)
        {
            navMeshAgent.speed = walkingSpeed;
        }
        if (!hasPatrolPoint) FindPatrolPoint();

        if (hasPatrolPoint) navMeshAgent.SetDestination(currentPatrolPoint);

        if (Vector3.Distance(transform.position, currentPatrolPoint) < 1f)
            hasPatrolPoint = false;
    }

    private void Chase()
    {
        if (playerTransform != null)
        {
            navMeshAgent.SetDestination(playerTransform.position);
            navMeshAgent.speed = chasingSpeed;
            isChasing = true;
        }
    }

    private void UpdateBehaviourState()
    {
        if (!isPlayerVisible && !isPlayerInRange)
        {
            Patrol();
        }
        else if (isPlayerVisible && !isPlayerInRange)
        {
            Chase();
        }

    }

}
