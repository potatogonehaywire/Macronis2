using UnityEngine;
using UnityEngine.UI;

public class calmness_bar : MonoBehaviour
{
    [SerializeField] private GameObject panic1;
    [SerializeField] private GameObject panic2;
    [SerializeField] private GameObject failScreen;
    [SerializeField] private AudioSource breathingAudio;
    private float calmLevel;
    private float maxCalmLevel = 50;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (failScreen.activeInHierarchy == false)
        {
            if (calmLevel > 0){
                calmLevel -= 3 * Time.deltaTime;
                transform.localScale = new Vector3 (calmLevel/maxCalmLevel, 1, 1);

                breathingAudio.GetComponent<AudioSource>().volume = Mathf.Clamp(1, 0, 1 - calmLevel * 0.5f /maxCalmLevel);
            }

            if (!SceneData.lowVision)
            {
                panic1.GetComponent<RawImage>().color = new Color(0,0,0,Mathf.Min((maxCalmLevel - calmLevel) / maxCalmLevel, 1f));
                panic2.GetComponent<Image>().color = new Color(0,0,0,Mathf.Min((maxCalmLevel - calmLevel) /maxCalmLevel, 1f));
            }

            

        }
        else
        {
            breathingAudio.Stop();

            if (!SceneData.lowVision)
            {
                panic1.GetComponent<RawImage>().color = new Color(0,0,0,0.6f);
                panic2.GetComponent<Image>().color = new Color(0,0,0,0);
            }
            
        }
        
    }

    public void AddCalm(float calmGained){
        calmLevel += calmGained;
            if (calmLevel > maxCalmLevel){
                calmLevel = maxCalmLevel;
            };
    }

    public void StartCalm(int phase)
    {
        breathingAudio.Play();

        if (phase == 0){
            calmLevel = maxCalmLevel * 2 / 3;
        }
        else
        {
            AddCalm(15);
        }
    }

}
