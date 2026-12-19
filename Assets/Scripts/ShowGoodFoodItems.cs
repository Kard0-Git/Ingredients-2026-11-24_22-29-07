using UnityEngine;

public class ShowGoodFoodItems : MonoBehaviour


{
    IngrediantDetector food_items_detected;

    public void ShowGoodFood()
    {
        food_items_detected = FindAnyObjectByType<IngrediantDetector>();

        food_items_detected.GenerateSoupReceipe();
    }
   
}
