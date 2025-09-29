using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;             

public class AgentScript : MonoBehaviour
{
    public Transform[] patrolPoints;
    public float distanciaParaPerder = 1f;
    private float visionRango = 7.5f;
    public float tiempoParaPerder = 2f; 
    public Transform rayOrigin;      
    public Animator anim;
    private NavMeshAgent agent;
    private int currentPatrolIndex;
    private Transform player;
    private bool isChasing = false;
    private float timeSinceLastSeen = 0f;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        player = GameObject.Find("Player").transform; 
        currentPatrolIndex = 0;
        GoToNextPatrolPoint();
    }
    void Update()
    {
        if (!isChasing)
        {
            Patrol();
            DetectPlayer();
        }
        else
        {
            ChasePlayer();
        }
        float speed = agent.velocity.magnitude;
        anim.SetFloat("Speed", speed);
    }

    void Patrol()
    {
        if (!agent.pathPending && agent.remainingDistance < distanciaParaPerder)
        {
            currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
            GoToNextPatrolPoint();
        }
    }

    void GoToNextPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;
        agent.destination = patrolPoints[currentPatrolIndex].position;
    }

    void DetectPlayer()
    {
        RaycastHit hit;
        Vector3 dir = (player.position - rayOrigin.position).normalized;
        if (Physics.Raycast(rayOrigin.position, dir, out hit, visionRango))
        {
            if (hit.collider.gameObject.name.Contains("Player"))
            {
                isChasing = true;
                agent.destination = player.position;
                timeSinceLastSeen = 0f;
            }
        }
    }

    void ChasePlayer()
    {
        if (player == null) return;

        agent.destination = player.position;

        RaycastHit hit;
        Vector3 dir = (player.position - rayOrigin.position).normalized;

        if (Physics.Raycast(rayOrigin.position, dir, out hit, visionRango))
        {
            if (hit.collider.gameObject.name.Contains("Player"))
            {
                timeSinceLastSeen = 0f;
            }
            else
            {
                timeSinceLastSeen += Time.deltaTime;
            }
        }
        else
        {
            timeSinceLastSeen += Time.deltaTime;
        }

        if (timeSinceLastSeen >= tiempoParaPerder)
        {
            isChasing = false;
            GoToNextPatrolPoint();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name.Contains("Player"))
        {
            SceneManager.LoadScene("GameOver");
        }
    }
}


