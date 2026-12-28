using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Response : MonoBehaviour
{
    private Canvas canvas;
    [SerializeField] private AudioSource clickSound;
    private bool dragging = false;

    public void DragHandler(BaseEventData data)
    {
        if (!dragging)
        {
            clickSound.Play();
            dragging = true;
        }
        PointerEventData pointerData = (PointerEventData)data;
        Vector2 position;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)canvas.transform,
            pointerData.position,
            canvas.worldCamera,
            out position
        );

        transform.position = canvas.transform.TransformPoint(position);
    }

    public void EndDragHandler(BaseEventData data)
    {
        dragging = false;

        PointerEventData pointerData = (PointerEventData)data;

        Debug.Log(transform.position);

        if (transform.GetComponentInParent<ResponseManager>().hoverRegister){
            transform.parent.GetComponent<ResponseManager>().AddPhrase(GetComponentInChildren<Text>().text);
            gameObject.SetActive(false);
        }
    }
    //     [SerializeField] private Canvas canvas;

    // public void OnDrag(PointerEventData eventData)
    // {
    //     RectTransformUtility.ScreenPointToLocalPointInRectangle(
    //         (RectTransform)canvas.transform,
    //         eventData.position,
    //         canvas.worldCamera,
    //         out Vector2 position
    //     );

    //     transform.position = canvas.transform.TransformPoint(position);
    // }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        canvas = GetComponentInParent<Canvas>();
        if (SceneData.lowVision)
        {
            GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
        }
        else
        {
            GetComponent<RectTransform>().localScale = new Vector3(0.7f, 0.7f, 0.7f);
        }
        
        
    }

    // Update is called once per frame
    void Update()
    {
    }
}
