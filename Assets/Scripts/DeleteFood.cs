using Unity.VisualScripting;
using UnityEngine;

public class DeleteFood : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Good_Ingrediant") || collision.gameObject.CompareTag("Bad_Ingrediant"))
        {
            Destroy(collision.gameObject, 0.5f); 
        }
    }

    
}
