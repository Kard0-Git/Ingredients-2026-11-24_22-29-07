using System.Collections.Generic;
using UnityEngine;

public class SpawnFood : MonoBehaviour
{

    public List<GameObject> Food;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    
    }

    public void SpawnIngredients()
    {

        int Random_food = Random.Range(0,Food.Count);


    Instantiate(Food[Random_food],transform.position,Quaternion.identity);
            
    }
}
