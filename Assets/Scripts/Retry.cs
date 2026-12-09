using UnityEngine;


public class Retry : MonoBehaviour
{

    [SerializeField] private GameObject responseManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartFromPrevious()
    {
        responseManager.GetComponent<ResponseManager>().Restart();
    }
}
