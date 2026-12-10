using UnityEngine;
using UnityEngine.UI;

public class calmness_bar : MonoBehaviour
{
    [SerializeField] private GameObject panic1;
    [SerializeField] private GameObject panic2;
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
            calmLevel -= 1 * Time.deltaTime;
            transform.localScale = new Vector3 (calmLevel/maxCalmLevel, 1, 1);
        }

        panic1.GetComponent<RawImage>().color = new Color(0,0,0,Mathf.Min((maxCalmLevel - calmLevel) / maxCalmLevel, 1f));
        panic2.GetComponent<Image>().color = new Color(0,0,0,Mathf.Min((maxCalmLevel - calmLevel) /maxCalmLevel, 1f));

    }

    public void AddCalm(float calmGained){
        calmLevel += calmGained;
            if (calmLevel > maxCalmLevel){
                calmLevel = maxCalmLevel;
            };
    }

}
