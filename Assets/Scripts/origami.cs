using UnityEngine;

public class origami : MonoBehaviour
{
    [SerializeField] private Material[] stepMats;
    [SerializeField] private calmness_bar calmBar;
    [SerializeField] private GameObject Arrow;

    private string[] stepKeys = {"s","w", "d", "a", "d", "s", "a", "w", "d", "s", "a", "d", "w", "w", "a", "d"};
    private int step;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        step = 1;
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(stepKeys[step])){
            if (step == 0){
                calmBar.AddCalm(10);
            }
            GetComponent<Renderer>().material = stepMats[step];
    
            step += 1;
            if (step >= 16){
                step = 0;
                }

            switch (stepKeys[step]){
                case "w":
                    Arrow.transform.rotation = Quaternion.Euler (0, 0, 0);
                    break;
                case "a":
                    Arrow.transform.rotation = Quaternion.Euler (0, 0, 90);
                     break;
                case "s":
                    Arrow.transform.rotation = Quaternion.Euler (0, 0, 180);
                     break;
                default:
                    Arrow.transform.rotation = Quaternion.Euler (0, 0, 270);
                     break;
            }
        }

    }

}
