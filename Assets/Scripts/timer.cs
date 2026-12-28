using UnityEngine;

public class timer : MonoBehaviour
{
    [SerializeField] private GameObject failScreen;
    public AudioSource heartbeat;
    public float timeLeft;
    public float maxTimeLeft;
    
    private float[] timeLimit = {20, 40, 15, 30, 30};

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

            heartbeat.GetComponent<AudioSource>().volume = Mathf.Clamp(1, 0, 1 - timeLeft * 0.5f / maxTimeLeft) * 0.8f;
            heartbeat.GetComponent<AudioSource>().pitch = Mathf.Clamp(1, 0, 1 - timeLeft / maxTimeLeft) + 0.8f;

        }else{
            failScreen.SetActive(true);
            heartbeat.Stop();
        }
        
    }

    public void ChangeLimit(int phase)
    {
        heartbeat.Play();
        failScreen.SetActive(false);
        maxTimeLeft = timeLimit[phase];
        timeLeft = maxTimeLeft;
    }

}
