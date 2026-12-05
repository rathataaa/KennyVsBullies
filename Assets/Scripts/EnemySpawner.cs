using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Bully[] bullies;
    [SerializeField] private Transform[] spawnPoints; // empty gameobjects

    [SerializeField] private Transform player; //kenny

    [SerializeField] private Transform[] patrolPoints; //points for the bullies when rthey are far away

    [SerializeField] private float minSpeed = 3f; //slowest
    [SerializeField] private float maxSpeed = 6f; //fastest

    [Range(0f, 1f)]
    [SerializeField] private float fastChance = 0.5f; //chance to spawn a fast bully

    [SerializeField] private float fastBullies = 8f; //extra fast bullies
   
   [SerializeField] private float spawnDelay = 3f; //time between spawns

    [SerializeField] private float minDelay = 0.5f; //tshortest waitiing time
   
    [SerializeField] private float speedUpPerSpawn= 2f; //shorter each spwan
   
   [SerializeField] private int perSpawn = 2; // how nany eacg tuine

   [SerializeField] private int maxBullies = 30;
   
   private float delay; //wating time that counts
   
   private float timer; //how long sicne last spwaan    
   
   // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        delay = spawnDelay;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer < delay) return;
        timer = 0f;
        for (int i = 0; i < perSpawn; i++)
            SpawnBully();

        delay = Mathf.Max(minDelay, delay - speedUpPerSpawn); //shorter time each time (GIVES PRESXSURE HAHAHA)

    }

    void SpawnBully()

    {
        if(Bully.Count >= maxBullies) return; //if there are too many bullies, dont spawn more
            
        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];

        //random spawning
        Vector3 pos = point.position + new Vector3(Random.Range(-2f, 2f), 0f, Random.Range(-2f, 2f));
        if (!NavMesh.SamplePosition(pos, out NavMeshHit hit, 3f, NavMesh.AllAreas)) return; //if the position is not on the navmesh, dont spawn
        
        Bully prefab = bullies[Random.Range(0, bullies.Length)];
        Bully bully = Instantiate(prefab, hit.position, point.rotation);
        
        bully.player = player;
        bully.patrolPoints = patrolPoints;

        NavMeshAgent agent = bully.GetComponent<NavMeshAgent>();
        bool isFast = Random.value < fastChance;
        if (isFast)
        {
            agent.speed = Random.Range(maxSpeed, maxSpeed + fastBullies);
        }
        else
        {
            agent.speed = Random.Range(minSpeed, maxSpeed);
        }

        agent.avoidancePriority = Random.Range(30, 50); //random priority to avoid collisions

    }
}
