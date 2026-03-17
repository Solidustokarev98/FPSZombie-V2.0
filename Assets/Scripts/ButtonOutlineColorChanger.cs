using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonOutlineColorChanger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Outline outline; // компонент Outline, отвечающий за обводку
    public Color normalColor = Color.clear; // исходный цвет рамки
    public Color hoverColor = Color.yellow; // цвет при наведении

    void Reset()
    {
        // Попытка автоматически получить компонент Outline, если он есть
        outline = GetComponent<Outline>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (outline != null)
        {
            outline.effectColor = hoverColor;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (outline != null)
        {
            outline.effectColor = normalColor;
        }
    }
}