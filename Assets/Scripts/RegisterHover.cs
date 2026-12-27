using UnityEngine;

public class RegisterHover : MonoBehaviour
{

    [SerializeField] private GameObject responseHolder; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    void OnMouseOver()
    {
        responseHolder.GetComponent<ResponseManager>().hoverRegister = true;
    }

    void OnMouseExit()
    {
        responseHolder.GetComponent<ResponseManager>().hoverRegister = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
