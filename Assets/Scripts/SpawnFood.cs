using System.Threading;
using UnityEngine;

public class SpawnFood : MonoBehaviour
{

    public GameObject ingridient;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    
    }

    public void SpawnIngredients()
    {

    Instantiate(ingridient,transform.position,Quaternion.identity);
            
    }
}
