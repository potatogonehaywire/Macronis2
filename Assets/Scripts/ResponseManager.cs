using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ResponseManager : MonoBehaviour
{
    [SerializeField] private GameObject smallRes;
    [SerializeField] private GameObject mediumRes;
    [SerializeField] private GameObject largeRes;
    [SerializeField] private GameObject timer;
    [SerializeField] private GameObject register;
    [SerializeField] private GameObject failScreen;
    [SerializeField] private GameObject paperCrane;
    [SerializeField] private GameObject calmBar;

    private Text responseText;

    private int xMax = 1680;
    private int xMin = 300;
    private int yMax = 1000;
    private int yMin = 60;
    
    List<string[]> requiredTexts = new List<string[]>
    {
    new string[] {"I'm ", "good."},
    new string[]  {"I ", "would ", "like ", "to", " have" ," a", " macaroni" ," burger."},
    new string[] {"Yes,",  " with", " cola."},
    new string[] {"Di" , "ne ",  "i", "n."},
    new string[] {"D", "e", "b", "it " , "C", "a", "r", "d."}
    };


    private string[] extraText = {"uhhh", "WHat?", "don't", "remember", "anything", "hate", "this", "lalala", "erm", "uh", "potato", "cats", "study", 
    "looking", "at", "me", "AHHHHHH", "crane", "up", "down", "left", "right", "staring", "scared", "cry", "chicken", "fries", "juice", "cash", "m", "f"};

    private string spokenSentence;
    private string[] requiredSentences = {"I'm good.", "I would like to have a macaroni burger.", "Yes, with cola.", "Dine in.", "Debit Card."};
    
    public int phase = 0;
    private int phraseCounter = 0;
    public bool hoverRegister = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ChangePhase();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddPhrase(string phrase){

        spokenSentence += phrase;
        

        if (spokenSentence == requiredSentences[phase]){
            phase++;
            ChangePhase();
        }
        else
        {
            phraseCounter++;

        if (phraseCounter >= requiredTexts[phase].Length)
        {
            failScreen.SetActive(true);
        }
        }

        
    }

    void SetupPhrases(){
        
        for (int i = 0; i < requiredTexts[phase].Length ; i++)
        {
            Vector2 spawnPos = new Vector2(Random.Range(xMin,xMax), Random.Range(yMin,yMax));
            if (requiredTexts[phase][i].Length < 3) {
                GameObject newPhrase = Instantiate(smallRes,spawnPos,Quaternion.identity, transform);
                newPhrase.GetComponentInChildren<Text>().text = requiredTexts[phase][i];
            }
            else if (requiredTexts[phase][i].Length < 5){
                GameObject newPhrase = Instantiate(mediumRes,spawnPos,Quaternion.identity, transform);
                newPhrase.GetComponentInChildren<Text>().text = requiredTexts[phase][i];
            }
            else
            {
                GameObject newPhrase = Instantiate(largeRes,spawnPos,Quaternion.identity, transform);
                newPhrase.GetComponentInChildren<Text>().text = requiredTexts[phase][i];
            }

        }

        if (!SceneData.lowVision)
        {
            for (int i = 0; i < (Random.Range(Mathf.Max(0, phase - 2), phase + 3)); i++)
            {

                Vector2 fillerPos = new Vector2(Random.Range(xMin,xMax), Random.Range(yMin,yMax));
                string fillerText = extraText[Random.Range(0, extraText.Length)];
                if (fillerText.Length < 3) {
                    GameObject newPhrase = Instantiate(smallRes,fillerPos,Quaternion.identity, transform);
                    newPhrase.GetComponentInChildren<Text>().text = fillerText;
                }
                else if (fillerText.Length <= 5){
                    GameObject newPhrase = Instantiate(mediumRes,fillerPos,Quaternion.identity, transform);
                    newPhrase.GetComponentInChildren<Text>().text = fillerText;
                }
                else
                {
                    GameObject newPhrase = Instantiate(largeRes,fillerPos,Quaternion.identity, transform);
                    newPhrase.GetComponentInChildren<Text>().text = fillerText;
                }
                
            }
        }


    }

    void ChangePhase(){
        
        if (phase <= 4)
        {
            spokenSentence = null;
            phraseCounter = 0;
            calmBar.GetComponent<calmness_bar>().StartCalm(phase);
            paperCrane.GetComponent<origami>().StartFolding();
            
            foreach (Transform child in transform)
            {
            Destroy(child.gameObject);
            }
            SetupPhrases();
            timer.GetComponent<timer>().ChangeLimit(phase);
            register.GetComponent<register_speech>().NextLine(phase);
        }
        else
        {
            SceneManager.LoadScene("WinScreen");
        }
        
    }

    public void Restart()
    {
        if (phase > 0)
        {
            phase--;
        }

        ChangePhase();
    }
}
