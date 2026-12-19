using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class IngrediantDetector : MonoBehaviour
{

    public List<GameObject> Fresh_food;
    public List<string> Good_food_names;
    public List<GameObject> Bad_food;

    public List<string> Bad_food_names;

    bool detectObject = false;
    bool isObjectInbowl = false;

    Dictionary<string,int> Good_food_frequency = new Dictionary<string, int>();

   
// Track ingrediants collected and display the name of them along with how many we have
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Good_Ingrediant"))
        {

            if (!detectObject)
            {
            detectObject = true;
            Good_food_names.Add(collision.gameObject.name);
            Fresh_food.Add(collision.gameObject);


            //Debug.Log($"Food name: {collision.gameObject.name} fresh food {Fresh_food.Count}");
        

            detectObject = false;

            }
            
          
        }
// Do the same for the bad ingreidiants
        if (collision.gameObject.CompareTag("Bad_Ingrediant"))
        {
            Bad_food.Add(collision.gameObject);
            //Debug.Log($"Bad food amount {Bad_food.Count}");
        }

     
    }

// if we collect too many good ingredients, delete all of them
    void OnTriggerStay2D(Collider2D collision)
    {
        
        if (collision.gameObject.CompareTag("Good_Ingrediant"))
        {
      
              //   if(Fresh_food.Count >= 3)
            

                // foreach(GameObject food in Fresh_food)
                // {
                //     Destroy(food);
            
                // }

                // Fresh_food.Clear();

        

                    
            
           
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Good_Ingrediant"))
        {
            Good_food_names.Remove(collision.gameObject.name);
        }
    }

    //Find frequencies of names in array
    public void GenerateSoupReceipe()
    {
        

        foreach (string g_food in Good_food_names)
        {
            if (Good_food_frequency.ContainsKey(g_food))
            {
                Good_food_frequency[g_food] += 1;
            }
            else
            {
                Good_food_frequency[g_food] = 1;
            }
        }
  // display them
        foreach(var word in Good_food_frequency)
        {
            
            Debug.Log($"{word.Key} : {word.Value}");
        }
      
      // display the key value pair with the highest value
      var highest_frequency = Good_food_frequency.Max(word => word.Key + word.Value);

      
      var highest_amount = Good_food_frequency.Max(food => food.Value);
       
       int second_max = 0;
      //Getting the current second highest value
      foreach(var item in Good_food_frequency.Values)
        {
           
            
            if(item>second_max && item < highest_amount)
            {
                second_max = item;
            }
        }

       Debug.Log($"Maximum value: {highest_frequency}");
       Debug.Log($"Second highest value {second_max}");

        

    }

}
