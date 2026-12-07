using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject small;
    public GameObject medium;
    public GameObject large;
    
    private string[] requiredText1 = {"I'm ", "good"};
    private string[] requiredText2 = {"I ", "would ", "like ", "to", " have" ," a", " macaroni" ," burger"};
    private string[] requiredText3 = {"Yes",  " with", " cola"};
    private string[] requiredText4 = {"Di" , "ne ",  "i", "n"};
    private string[] requiredText5 = {"D", "e", "b", "it " , "C", "a", "r", "d"};
    private string[] extraText = {"uhhh", "WHat?", "don't", "remember", "anything", "hate", "this", "lalala", "erm", "uh", "potato", "cats", "study", 
    "looking", "at", "me", "AHHHHHH", "crane", "up", "down", "left", "right", "staring", "scared", "cry", "chicken", "fries", "juice", "cash", "m", "f"};


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
    }

    void SetupPhrases(){

        // Instantiate(Prefab,Spawnpoint.position,Spawnpoint.rotation,YourParent
        // );
    }
}
