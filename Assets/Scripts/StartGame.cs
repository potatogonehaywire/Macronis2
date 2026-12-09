using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;


public class StartGame : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnButtonClicked()
    {
        SceneManager.LoadScene("Main");
    }
}
