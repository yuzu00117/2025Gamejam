using UnityEngine;
using UnityEngine.EventSystems;

public class UIButtonScale : MonoBehaviour,
    ISelectHandler, IDeselectHandler,
    IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] Vector3 selectedScale = new Vector3(1.1f, 1.1f, 1.1f);
    [SerializeField] float lerpSpeed = 10f;

    Vector3 defaultScale;
    bool highlighted;

    void Awake() => defaultScale = transform.localScale;

    void Update()
    {
        var target = highlighted ? selectedScale : defaultScale;
        transform.localScale = Vector3.Lerp(transform.localScale, target,
                       Time.unscaledDeltaTime * lerpSpeed);
    }

    public void OnSelect(BaseEventData _) => highlighted = true;
    public void OnDeselect(BaseEventData _) => highlighted = false;
    public void OnPointerEnter(PointerEventData _) => highlighted = true;
    public void OnPointerExit(PointerEventData _) => highlighted = false;

}
