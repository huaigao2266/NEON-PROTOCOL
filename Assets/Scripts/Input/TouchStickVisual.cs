using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>只负责摇杆圆点的视觉位置，不参与输入值计算。</summary>
public class TouchStickVisual : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    private RectTransform area;
    private RectTransform knob;
    private float radius;

    public void Initialize(RectTransform areaRect, RectTransform knobRect, float movementRadius)
    {
        area = areaRect;
        knob = knobRect;
        radius = movementRadius;
    }

    public void OnPointerDown(PointerEventData eventData) => UpdateKnob(eventData);
    public void OnDrag(PointerEventData eventData) => UpdateKnob(eventData);

    public void OnPointerUp(PointerEventData eventData)
    {
        if (knob != null)
            knob.anchoredPosition = Vector2.zero;
    }

    private void UpdateKnob(PointerEventData eventData)
    {
        if (area == null || knob == null)
            return;

        Vector2 localPosition;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            area, eventData.position, eventData.pressEventCamera, out localPosition))
        {
            knob.anchoredPosition = Vector2.ClampMagnitude(localPosition, radius);
        }
    }
}
