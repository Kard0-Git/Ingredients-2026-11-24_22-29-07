using System.Runtime.CompilerServices;
using UnityEngine;

public class MoveSpawner : MonoBehaviour
{

    public float countdown;
    public float tickspeed;

    public float speed_up_timer;

    public float new_tickspeed;

    
    public Collider2D MoveArea;

    SpawnFood food_spawning_logic;

    public float spawn_pos_offset;

    
    void Start()
    {
        countdown = tickspeed;

        MoveArea = FindAnyObjectByType<Collider2D>();



    }

    // Update is called once per frame
    void Update()
    {
        SpawnerPosition();
    }
// Setting the spawners position to be random based on the width of our spawn area
    public void SpawnerPosition()
    {

        food_spawning_logic = FindAnyObjectByType<SpawnFood>();

        countdown -= Time.deltaTime;

        if (countdown <= 0)
        {
    
        Vector2 new_position = transform.position;

        new_position.x = Random.Range(MoveArea.bounds.min.x + spawn_pos_offset,MoveArea.bounds.max.x - spawn_pos_offset);

   

        transform.position = new_position;


        countdown = tickspeed;

         if(tickspeed > new_tickspeed)
        {
            tickspeed -= speed_up_timer;
        }
        else
        {
            tickspeed = new_tickspeed;
        }

     
     
    
        food_spawning_logic.SpawnIngredients();

        }

        

    }

    
}

