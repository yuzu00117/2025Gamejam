using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UIButtonBrushHighlighter : MonoBehaviour,
    ISelectHandler, IDeselectHandler,
    IPointerEnterHandler, IPointerExitHandler
{
    [Tooltip("")]
    public GameObject brushImage;

    public void OnSelect(BaseEventData eventData)
        => ShowBrush(true);

    public void OnDeselect(BaseEventData eventData)
        => ShowBrush(false);

    public void OnPointerEnter(PointerEventData eventData)
         => ShowBrush(true);

    public void OnPointerExit(PointerEventData eventData)
        => ShowBrush(false);

    private void ShowBrush(bool on)
    {
        if (brushImage) brushImage.SetActive(on);
    }
}