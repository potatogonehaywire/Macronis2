using UnityEngine;
using System.Collections;
using UnityEngine.UI;




public class RehersalText : MonoBehaviour
{
    private int n = 0;
    [SerializeField] private GameObject startButton;
    private bool typing = false;
    private string[] rehersalDialogue = {"If the cashier asks \"How are you?\"", "Say \"I'm good.\"", 
                                    "If they ask \"What would you like to order?\"", "Reply \"I would like to have a macaroni burger.\"",
                                    "If they ask \"Would you like to make that a combo?\"", "Say \"Yes, with cola.\"", 
                                    "Finally, you want to \"Dine in.\" and pay with \"Debit card.\""};
    private float charactersPerSecond = 60;

    IEnumerator TypeText(string line)
    {
        float timer = 0;
        float interval = 1 / charactersPerSecond;
        string textBuffer = GetComponent<Text>().text + "\n";
        char[] chars = line.ToCharArray();
        int i = 0;
        typing = true;

        while (i < chars.Length)
        {
            if (timer < Time.deltaTime)
            {
               
                textBuffer += chars[i];
                
                GetComponent<Text>().text = textBuffer;
                timer += interval;
                i++;
            }
            else
            {
                timer -= Time.deltaTime;
                yield return null;
            }
        }

        typing = false;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (typing == false && Input.anyKey && n < rehersalDialogue.Length)
        {
            StartCoroutine(TypeText(rehersalDialogue[n]));
            n++;
        }

        if (n >= rehersalDialogue.Length)
        {
            startButton.SetActive(true);
        }

        
        
    }

}
