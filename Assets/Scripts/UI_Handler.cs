using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using TMPro;

public class UI_Handler : MonoBehaviour

{

public GameObject Show_Soup;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HideButton();
       
    }

    public void HideButton()
    {
        Show_Soup.SetActive(false);
    }

    public void Showbtn()
    {
        Show_Soup.SetActive(true);
    }

    
    
}
