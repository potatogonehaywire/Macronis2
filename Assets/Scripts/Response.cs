using UnityEngine;

using UnityEngine.EventSystems;

public class Response : MonoBehaviour
{
    [SerializeField] private Canvas canvas;

    public void DragHandler(BaseEventData data)
    {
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
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
