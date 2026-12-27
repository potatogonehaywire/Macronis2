using UnityEngine;

public class origami : MonoBehaviour
{
    private enum Dir { None, Up, Down, Left, Right }

    [SerializeField] private Material[] stepMats;
    [SerializeField] private calmness_bar calmBar;
    [SerializeField] private GameObject Arrow;

    private Dir[] stepKeys =
    {
        Dir.Down,Dir.Up, Dir.Right, Dir.Left, Dir.Right, Dir.Down, Dir.Left, Dir.Up, Dir.Right,
        Dir.Down, Dir.Left, Dir.Right, Dir.Up, Dir.Up, Dir.Left, Dir.Right
    };
    private int step;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (step >= stepKeys.Length) return;

        Dir pressed = GetPressedDirection();

        if (pressed == Dir.None) return;

        if (pressed == stepKeys[step]){
            if (step == 0){
                calmBar.AddCalm(12);
            }
            else
            {
                calmBar.AddCalm(4);
            }
            GetComponent<Renderer>().material = stepMats[step];
    
            step++;
            if (step >= 16){
                step = 0;
                }

            switch (stepKeys[step]){
                case Dir.Up:
                    Arrow.transform.localRotation = Quaternion.Euler (0, 0, 0);
                    break;
                case Dir.Left:
                    Arrow.transform.localRotation = Quaternion.Euler (0, 270, 0);
                     break;
                case Dir.Down:
                    Arrow.transform.localRotation = Quaternion.Euler (0, 180, 0);
                     break;
                default:
                    Arrow.transform.localRotation = Quaternion.Euler (0, 90, 0);
                     break;
            }
        }

    }

    private Dir GetPressedDirection()
    {
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) return Dir.Up;
        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) return Dir.Down;
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) return Dir.Left;
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) return Dir.Right;
        return Dir.None;
    }

    public void StartFolding()
    {
        GetComponent<Renderer>().material = stepMats[0];
        step = 1;
        Arrow.transform.localRotation = Quaternion.Euler (0, 0, 0);
    }

}
