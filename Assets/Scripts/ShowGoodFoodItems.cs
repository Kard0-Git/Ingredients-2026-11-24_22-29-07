using UnityEngine;

public class ShowSoupName : MonoBehaviour


{
    IngrediantDetector food_items_detected;

    public void ShowName()
    {
        food_items_detected = FindAnyObjectByType<IngrediantDetector>();

        food_items_detected.GenerateSoupName();
    }
   
}
