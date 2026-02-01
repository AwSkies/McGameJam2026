using System.Collections;
using System.Security.Permissions;
using UnityEngine;
using UnityEngine.AI;



// TODO: Implement HP, dead state, stunned state (ragdoll), despawning, attacking

// extend the Hit method to call base.Hit and then disable the enemy
// not sure how to disable the ai, i read online to set the maxSpeed to 0 but that might be too inneficient
// other solutions ive found just disable the ai module and thats a bad idea

// also we should make the ai stop moving when attacking
// for the being damaged part, ideally we should just call the player reference and let it handle the being hit part, just leave as todo if it does not exist.

public class EnemyAIScript : Hittable 
{
    [SerializeField] private int health = 3;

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

    [Header("Attack Settings")]
    [SerializeField] private float attackCooldown = 1f;
    private bool isOnAttackCooldown;

    private Rigidbody rb;

    // fields for hit
    [SerializeField] private float hitForce = 10f;
   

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

        rb = GetComponent<Rigidbody>();
    }

    public override void Hit(float knockback, Vector3 direction)
    {
        base.Hit(knockback, direction);
        // TODO: stop ai tracking
        
        if (health <= 0)
        {
            Die();
            return;
        }


        navMeshAgent.isStopped = true;
        navMeshAgent.velocity = Vector3.zero;
        navMeshAgent.enabled = false;

        navMeshAgent.isStopped = true;

        //stunned period
        Invoke(nameof(ResumeMovement), 0.5f); 
        //base.Hit();

    }

    //stun recovery
    private void ResumeMovement()
    {
        navMeshAgent.enabled = true;
        navMeshAgent.isStopped = false;
        navMeshAgent.isStopped = true;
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

    //perform attack

    private void Attack()
    {
        navMeshAgent.SetDestination(transform.position);

        if (playerTransform != null){
            playerTransform.LookAt(playerTransform);
        }
        if(!isOnAttackCooldown){
            
            //implement attack logic
            
            StartCoroutine(AttackCooldown());
        }
    }

    //attack cooldown
    private IEnumerator AttackCooldown()
    {
        isOnAttackCooldown = true;
        yield return new WaitForSeconds(attackCooldown);
        isOnAttackCooldown = false;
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
        else if (isPlayerVisible &&isPlayerInRange)
        {
            navMeshAgent.isStopped = true;
            rb.isKinematic = false;
            Vector3 force = new Vector3(-10, 100, 100);
            rb.AddForce(force, ForceMode.Impulse);
            //Attack();
        }

    }


    private void Die()
    {
       // Change sprite to ragdoll




    }


}
