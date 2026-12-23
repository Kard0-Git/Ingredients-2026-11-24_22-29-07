using TMPro;
using UnityEngine;

public class timerTextLogic : MonoBehaviour
{

    public float timerAmount;
    public TMP_Text timer_text;
    
    public float timer_to_start_text_timer;

    UI_Handler UI_stuff;

    MoveSpawner moveSpawner;
    

    void Start()
    {
       UI_stuff = FindAnyObjectByType<UI_Handler>();
       moveSpawner = FindAnyObjectByType<MoveSpawner>();
       
    }

    // Update is called once per frame
    void Update()
    {
        timer_to_start_text_timer -= Time.deltaTime;

        if (timer_to_start_text_timer <= 0)
        {
            timer_to_start_text_timer = 0;
            timerLogic();

        }

    }

    public void timerLogic()
    {
        timerAmount -= Time.deltaTime;
        timer_text.text = Mathf.Floor(timerAmount).ToString();

        if (timerAmount <= 0)
        {
            //Stop spawning food
            //Stop moving spawner
            //Show receipe name
            
            timerAmount = 0;
            timer_text.text = "0";
            moveSpawner.StopMovenmentAndSpawning();
            UI_stuff.Showbtn();
        }
    }
}
