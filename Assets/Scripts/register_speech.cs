using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class register_speech : MonoBehaviour
{
    private TextMeshPro dialogueText;

    private string[] dialogue = {"Hi, how are you?", "What would you like to order?", 
    "Would you like to make that a combo?", "Dine in or Takeout?", "How would you like to pay?"};

    private float charactersPerSecond = 30;

    IEnumerator TypeText(string line)
    {
        float timer = 0;
        float interval = 1 / charactersPerSecond;
        string textBuffer = null;
        char[] chars = line.ToCharArray();
        int i = 0;

        while (i < chars.Length)
        {
            if (timer < Time.deltaTime)
            {
                if (!SceneData.lowVision && Random.Range(0, 20) == 1 && chars[i] != ' '){
                    textBuffer += '_';
                }
                else if(!SceneData.lowVision && Random.Range(0, 20) == 9 && i > 0 && chars[i] != ' ' && chars[i-1] != ' '){
                    textBuffer += chars[i-1];
                }
                else{
                    textBuffer += chars[i];
                }
                
                dialogueText.text = textBuffer;
                timer += interval;
                i++;
            }
            else
            {
                timer -= Time.deltaTime;
                yield return null;
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dialogueText = GetComponentInChildren<TextMeshPro>();

        // if (SceneData.lowVision)
        // {
        //     GetComponent<RectTransform>().localPosition = new Vector2(-567, 259);
        //     GetComponent<RectTransform>().sizeDelta = new Vector2(150, 100);
        //     GetComponent<RectTransform>().localScale = new Vector3(5, 5, 1);
        //     dialogueText.fontSize = 30;
        //     dialogueText.GetComponent<RectTransform>().sizeDelta = new Vector2(197, 115);
        //     dialogueText.GetComponent<RectTransform>().localPosition = new Vector2(-10.2f, -5.1f);
        // }
        // else
        // {
        //     GetComponent<RectTransform>().sizeDelta = new Vector2(90, 90);
        //     GetComponent<RectTransform>().localScale = new Vector3(8, 5, 1);
        //     dialogueText.fontSize = 22;
        //     dialogueText.GetComponent<RectTransform>().sizeDelta = new Vector2(120, 100);
        //     dialogueText.GetComponent<RectTransform>().localPosition = new Vector2(-7.4f, -5f);
        // }

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void NextLine(int n)
    {
        StartCoroutine(TypeText(dialogue[n]));
    }
}
