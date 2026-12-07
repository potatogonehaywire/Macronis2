using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class register_speech : MonoBehaviour
{
    private Text dialogueText;

    private string[] dialogue = {"Hi, how are you?", "What would you like to order?", 
    "Would you like to make that a combo?", "Dine in or Takeout?", "How would you like to pay?"};

    private float charactersPerSecond = 50;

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
                if (Random.Range(0, 20) == 1 && chars[i] != ' '){
                    textBuffer += '_';
                }
                else if(Random.Range(0, 20) == 9 && i > 0 && chars[i] != ' ' && chars[i-1] != ' '){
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
        dialogueText = GetComponentInChildren<Text>();
        NextLine(0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void NextLine(int n)
    {
        StartCoroutine(TypeText(dialogue[n]));
    }
}
