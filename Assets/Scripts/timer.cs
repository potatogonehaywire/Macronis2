using UnityEngine;

public class timer : MonoBehaviour
{
    [SerializeField] private GameObject failScreen;
    public float timeLeft;
    public float maxTimeLeft;

    private float[] timeLimit = {10, 15, 10, 20, 15};

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {   
        if (timeLeft > 0 && failScreen.activeInHierarchy == false){
            timeLeft -= Time.deltaTime;
            transform.localScale = new Vector3(timeLeft/maxTimeLeft, 1, 1);
        }else{
            failScreen.SetActive(true);
        }
        
    }

    public void ChangeLimit(int phase)
    {
        failScreen.SetActive(false);
        maxTimeLeft = timeLimit[phase];
        timeLeft = maxTimeLeft;
    }

}
