using UnityEngine;
using UnityEngine.AI;

public class Bully : MonoBehaviour
{
    public static int Count; //shared by all bullies, so the spawner knows how many are alive 
    public Transform player; // the target the bully chases (kenny)
    public float chaseRange = 50f; // how close kenny must be before bully chases
    public Transform[] patrolPoints; // points for the bullies to partrol when they are too far away from keny
    
    private NavMeshAgent agent; // moves the bully on the navmesh
    private int currentPoint = 0; // just which partol point the bully is moving towards

    void OnEnable() //a new bullyh exits, count it !
    {
        Count++;
    }

    void OnDisable() //a bully is soaked to dEATH! so stop counting it
    {
        Count--;
    }
    void Start() 
    {
        agent = GetComponent<NavMeshAgent>();
        GoToNextPoint();
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position); //measure distance bewteen bully and kenny
        
        if (distance < chaseRange)
        {
            agent.SetDestination(player.position);
        }
        else
        {
            if (!agent.pathPending && agent.remainingDistance < 0.5f) // kenny is far away, when the bully reaches the patrol point, so go to next
                GoToNextPoint();
        }
    }

    void GoToNextPoint()
    {
        if (patrolPoints.Length == 0) return; // no patrol points, so do nothing
        agent.SetDestination(patrolPoints[currentPoint].position); // walk to currentpoint
        currentPoint = (currentPoint + 1) % patrolPoints.Length; // plus one to make sure that it loops back the first after last patrol point

    }
}