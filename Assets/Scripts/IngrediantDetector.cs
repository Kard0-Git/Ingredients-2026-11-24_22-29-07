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
    bool detectGoodObject = false;
    bool detectBadObject = false;
 // a dictionary to store the amount of a specific food item as a key value pair
    Dictionary<string,int> Good_food_frequency = new Dictionary<string, int>();
    Dictionary<string, int> Bad_food_frequency = new Dictionary<string, int>();

   
// Track ingrediants collected and display the name of them along with how many we have
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Good_Ingrediant"))
        {

            if (!detectGoodObject)
            {
            detectGoodObject = true;
            Good_food_names.Add(collision.gameObject.name);
            //Fresh_food.Add(collision.gameObject);


            //Debug.Log($"Food name: {collision.gameObject.name} fresh food {Fresh_food.Count}");
        
            detectGoodObject = false;

            }
            
          
        }
// Do the same for the bad ingreidiants
        if (collision.gameObject.CompareTag("Bad_Ingrediant"))
        {
            // switchs the flag in one statement so the flag resets as soon as the function executes
            if (!detectBadObject)
            {
                detectBadObject = true;
                Bad_food_names.Add(collision.gameObject.name);

                detectBadObject = false;
            }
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
    public void GenerateSoupName()
    {
        
    //if there is no key value pair, create at least one instance of it if a string name exists
    // if there is add 1 to the value. This tracks how many there are

    //  foreach(string b_food in Bad_food_names)
    //     {
    //         if (Bad_food_frequency.ContainsKey(b_food))
    //         {
    //             Bad_food_frequency[b_food]++;

    //         }
    //         else
    //         {
    //             Bad_food_frequency[b_food] = 1;
            
    //         }
    //     }

        foreach (string g_food in Good_food_names)
        {
            if (Good_food_frequency.ContainsKey(g_food))
            {
                Good_food_frequency[g_food]++;
               
            }
            else
            {
                Good_food_frequency[g_food] = 1;
            
            }
        }

        
     
    //Getting the highest frequency of a food item based on value
    // important for second highest value calculation
      

     // var Bad_food_highest_amount = Bad_food_frequency.Max(b_food => b_food.Value);


     // this is done again so we get the NAME of the highest occurence
     // var bad_food_highest_key_value = Bad_food_frequency.OrderByDescending(b_food_item => b_food_item.Value).First();

        //    Debug.Log($"Highest bad food amount and name: {bad_food_highest_key_value}");


      var fresh_food_highest_amount = Good_food_frequency.Max(food => food.Value);
      
      // Same thing as before but returns the key value pair of the highest item instead
      var fresh_food_highest_key_value = Good_food_frequency.OrderByDescending(item => item.Value).First();

       
       //Logic for finding the second highest food item frequency
       int fresh_food_second_max = 0;
       int bad_food_second_max = 0;

      //Getting the current second highest value
      // found this code snippet on the geek for geeks website
      foreach(var g_item in Good_food_frequency.Values)
        {
           
            if(g_item>fresh_food_second_max && g_item < fresh_food_highest_amount)
            {
                fresh_food_second_max = g_item;
                
            }
        }

        // foreach(var b_item in Bad_food_frequency.Values)
        // {
        //     if(b_item>bad_food_second_max && b_item < Bad_food_highest_amount)
        //     {
        //         bad_food_second_max = b_item;
        //     }
        // }

       // Get the name of the second highest value and add it onto a string
       // Since we got the 2nd highest val ourselves we need a custom way of getting keys 
        string g_second_highest_name = "";
        string b_second_highest_name = "";


        foreach(var food_word in Good_food_frequency.Keys)
        {
            if(Good_food_frequency[food_word] == fresh_food_second_max)
            {
                g_second_highest_name += food_word;

            }
        }

        foreach(var b_food_name in Bad_food_frequency.Keys)
        {
            if(Bad_food_frequency[b_food_name] == bad_food_second_max)
            {
                b_second_highest_name += b_food_name;
            }
        }

        

       //Constructing and formatting a soup name in output so it looks clean and nice

       string first_word = $"{fresh_food_highest_key_value.Key}";
       string second_word = $"{g_second_highest_name}";

       //Replace the first and second food name with the bad counterparts if its not equal to a good name


    //    if(first_word != $"{fresh_food_highest_key_value.Key}")
    //     {
    //         first_word.Replace(first_word,$"{bad_food_highest_key_value.Key}");
    //     }
       
    //    if(second_word != $"{g_second_highest_name}")
    //     {
    //         second_word.Replace(second_word, $"{b_second_highest_name }");
    //     }
      

      
       string first_word_trim = first_word.Replace("(Clone)", "");

       string second_word_trim = second_word.Replace("(Clone)", "");


       string full_sentence = $"{first_word_trim},{second_word_trim} soup";

       SoupNameText.text = full_sentence;

       Debug.Log(full_sentence);
        

    }

}
