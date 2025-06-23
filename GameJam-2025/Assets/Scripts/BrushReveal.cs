//using UnityEngine;
//using UnityEngine.UI;
//using UnityEngine.EventSystems;
//using System.Collections;

//public class BrushReveal : MonoBehaviour, ISelectHandler, IDeselectHandler
//{
//    [Tooltip("")]
//    public Image brushImage;
//    [Tooltip("")]
//    public float duration = 0.3f;

//    Coroutine revealCoroutine;


//    public void OnSelect(BaseEventData eventData)
//    {

//        if (revealCoroutine != null) StopCoroutine(revealCoroutine);

//        revealCoroutine = StartCoroutine(FillAnim(brushImage.fillAmount, 1f));
//    }


//    public void OnDeselect(BaseEventData eventData)
//    {
//        if (revealCoroutine != null) StopCoroutine(revealCoroutine);

//        revealCoroutine = StartCoroutine(FillAnim(brushImage.fillAmount, 0f));
//    }

//    IEnumerator FillAnim(float from, float to)
//    {
//        float t = 0f;
//        while (t < duration)
//        {
//            t += Time.unscaledDeltaTime;
//            brushImage.fillAmount = Mathf.Lerp(from, to, t / duration);
//            yield return null;
//        }
//        brushImage.fillAmount = to;
//    }
//}
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class BrushReveal : MonoBehaviour,
    ISelectHandler, IDeselectHandler,    
    IPointerEnterHandler, IPointerExitHandler 
{
    public Image brushImage;
    public float duration = 0.3f;
    Coroutine revealCoroutine;

    
    public void OnSelect(BaseEventData eventData) => Reveal();
    public void OnPointerEnter(PointerEventData e) => Reveal();

   
    public void OnDeselect(BaseEventData eventData) => Hide();
    public void OnPointerExit(PointerEventData e) => Hide();

    void Reveal()
    {
       
        brushImage.fillAmount = 0f;
        if (revealCoroutine != null) StopCoroutine(revealCoroutine);
        revealCoroutine = StartCoroutine(FillAnim(0f, 1f));
    }

    void Hide()
    {
        if (revealCoroutine != null) StopCoroutine(revealCoroutine);
        revealCoroutine = StartCoroutine(FillAnim(brushImage.fillAmount, 0f));
    }

    IEnumerator FillAnim(float from, float to)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            brushImage.fillAmount = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        brushImage.fillAmount = to;
    }
}

