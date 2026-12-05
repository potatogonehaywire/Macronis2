using UnityEngine;

public class timer : MonoBehaviour
{

    public float timeLeft;
    public float maxTimeLeft;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        maxTimeLeft = 10;
        timeLeft = maxTimeLeft;
    }

    // Update is called once per frame
    void Update()
    {   
        if (timeLeft > 0){
            timeLeft -= Time.deltaTime;
            transform.localScale = new Vector3(timeLeft/maxTimeLeft, 1, 1);
        }else{
            timeLeft = maxTimeLeft;
        }
        
    }
}
