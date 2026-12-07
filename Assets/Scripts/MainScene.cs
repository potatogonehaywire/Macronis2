using UnityEngine;
using UnityEngine.UI;

public class MainScene : MonoBehaviour
{
    public string spokenSentence;
    private string[] requiredSentences = {"I'm good", "I would like to have a macaroni burger", "Yes with cola", "Dine in", "Debit Card"};
    public int phase = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddPhrase(string phrase){
        spokenSentence += phrase;
        Debug.Log(spokenSentence);
        if (spokenSentence == requiredSentences[phase]){
            phase ++;
            spokenSentence = null;
            ChangePhase(phase);
        }
    }

    void ChangePhase(int phase){

    }
}
