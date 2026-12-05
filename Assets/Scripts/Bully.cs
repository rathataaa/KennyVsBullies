using UnityEngine;
using UnityEngine.AI;

public class Bully : MonoBehaviour
{
    public static int Count; //shared by all bullies, so the spawner knows how many are alive 
    public Transform player; // the target the bully chases (kenny)
    
    private NavMeshAgent agent; // moves the bully on the navmesh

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

    } 

    void Update()
    {
        agent.SetDestination(player.position); //always chase kenny, but only if he is close enough
    }
}