using UnityEngine;
using UnityEngine.UI;

public class LowVisionToggle : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (SceneData.lowVision)
        {
            GetComponent<Text>().text = "Turn off Low Vision Mode";
        }
        else
        {
            GetComponent<Text>().text = "Turn on Low Vision Mode";
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ToggleVision()
    {
        SceneData.lowVision = !SceneData.lowVision;
        if (SceneData.lowVision)
        {
            GetComponent<Text>().text = "Turn off Low Vision Mode";
        }
        else
        {
            GetComponent<Text>().text = "Turn on Low Vision Mode";
        }
            

    }
}


public static class SceneData
{
    public static bool lowVision = false;
}
