using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;


public class IngrediantDetector : MonoBehaviour
{

    public List<GameObject> Fresh_food;
    public List<string> Good_food_names;
    public List<GameObject> Bad_food;

    public List<string> Bad_food_names;
    public TMP_Text SoupNameText;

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

    //Function that generates soup names dynamically based on how much ingredients one has collected
    // first name of the soup is the highest amount of a specific food item
    // the second name is the second highest amount of an item
    // only works for FRESH ingrediants at the moment
    public void GenerateSoupReceipe()
    {
        
    //Counting the different ingrediants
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
  
     
    //Getting the highest frequency of a food item based on value
    // important for second highest value calculation


      
      var highest_amount = Good_food_frequency.Max(food => food.Value);
      
      // Same thing as before but returns the key value pair of the highest item instead
      var fresh_food_highest_key_value = Good_food_frequency.OrderByDescending(item => item.Value).First();

       
       //Logic for finding the second highest food item frequency
       int second_max = 0;

      //Getting the current second highest value
      foreach(var item in Good_food_frequency.Values)
        {
           
            if(item>second_max && item < highest_amount)
            {
                second_max = item;
                
            }
        }

       // Getting the key of the second most frequeny object 
        string second_highest_name = "";

        foreach(var food_word in Good_food_frequency.Keys)
        {
            if(Good_food_frequency[food_word] == second_max)
            {
                second_highest_name += food_word;

            }
        }

       //Constructing and formatting a soup name in output so it looks clean and nice

       string first_word = $"{fresh_food_highest_key_value.Key}";
       string second_word = $"{second_highest_name}";

       string first_word_trim = first_word.Replace("(Clone)", "");

       string second_word_trim = second_word.Replace("(Clone)", "");

       string full_sentence = $"{first_word_trim},{second_word_trim} soup";

       SoupNameText.text = full_sentence;

       Debug.Log(full_sentence);



        

    }

}
