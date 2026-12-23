
using UnityEngine;

public class MoveSpawner : MonoBehaviour
{

    public float countdown;
    public float tickspeed;

    public float speed_up_timer;

    public float speed_up_limit;

    // public Transform left_boundry;
    // public Transform right_boundry;
    
 
    SpawnFood food_spawning_logic;

    public float spawner_position_limit;
    bool stopSpawnerMovenment = false;

    bool turnoffspawner = false;

    void Start()
    {
        countdown = tickspeed;

        // left_boundry = FindAnyObjectByType<Transform>();
        // right_boundry = FindAnyObjectByType<Transform>();

    }

    // Update is called once per frame
    void Update()
    {
        SpawnerPosition();
    }
// Setting the spawners position to be random based on the width of our spawn area
    public void SpawnerPosition()
    {

        if (!turnoffspawner)
        {
            food_spawning_logic = FindAnyObjectByType<SpawnFood>();

        countdown -= Time.deltaTime;

        if (countdown <= 0)
        {
    
            
    
        Vector2 new_position = transform.position;

        new_position.x = Random.Range(-spawner_position_limit,spawner_position_limit);

        transform.position = new_position;

        countdown = tickspeed;


// Setting a spawn speed limit
         if(tickspeed > speed_up_limit)
        {
            tickspeed -= speed_up_timer;
        }
        else
        {
            tickspeed = speed_up_limit;
        }

        food_spawning_logic.SpawnIngredients();

        }
        }
        

        

    }

    public void StopMovenmentAndSpawning()
    {
        turnoffspawner = true;
    }

    
}

