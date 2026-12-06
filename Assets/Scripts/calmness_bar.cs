using UnityEngine;

public class calmness_bar : MonoBehaviour
{
    private float calmLevel;
    private float maxCalmLevel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        maxCalmLevel = 50;
        calmLevel = maxCalmLevel / 2;
    }

    // Update is called once per frame
    void Update()
    {
        if (calmLevel > 0){
            calmLevel -= 2 * Time.deltaTime;
            transform.localScale = new Vector3 (calmLevel/maxCalmLevel, 1, 1);
        }
        else{
            calmLevel = maxCalmLevel/2;
        }


    }

    public void AddCalm(float calmGained){
        calmLevel += calmGained;
            if (calmLevel > maxCalmLevel){
                calmLevel = maxCalmLevel;
            };
    }

}
