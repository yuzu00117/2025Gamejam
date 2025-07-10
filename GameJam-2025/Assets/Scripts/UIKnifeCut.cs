//using UnityEngine;
//using UnityEngine.EventSystems;
//using UnityEngine.UI;
//using System.Collections;

//[RequireComponent(typeof(Button))]
//public class UIKnifeCut : MonoBehaviour, ISelectHandler
//{
//    [Header("")]
//    public Image slashImage;
//    public Image leftHalf;
//    public Image rightHalf;

//    [Header("")]
//    public float cutSpeed = 2000f;
//    public float splitDistance = 200f;
//    public float splitDuration = 0.5f;
//    public float fadeDuration = 0.3f;

//    public void OnSelect(BaseEventData eventData)
//    {
//        StartCoroutine(CutAndSplit());
//    }

//    private IEnumerator CutAndSplit()
//    {

//        rightHalf.gameObject.SetActive(false);
//        slashImage.gameObject.SetActive(true);

//        var slashRT = slashImage.rectTransform;
//        var leftRT = leftHalf.rectTransform;
//        var rightRT = rightHalf.rectTransform;


//        Vector2 startPos = slashRT.anchoredPosition;
//        startPos.x = leftRT.rect.xMin - slashRT.rect.width;
//        slashRT.anchoredPosition = startPos;

//        float targetX = leftRT.rect.center.x;
//        while (slashRT.anchoredPosition.x < targetX)
//        {
//            slashRT.anchoredPosition += Vector2.right * cutSpeed * Time.unscaledDeltaTime;
//            yield return null;
//        }


//        rightHalf.gameObject.SetActive(true);
//        slashImage.gameObject.SetActive(false);


//        Vector2 leftStart = leftRT.anchoredPosition;
//        Vector2 rightStart = rightRT.anchoredPosition;
//        Vector2 leftEnd = leftStart + new Vector2(-splitDistance, splitDistance);
//        Vector2 rightEnd = rightStart + new Vector2(splitDistance, -splitDistance);

//        float t = 0f;
//        while (t < splitDuration)
//        {
//            t += Time.unscaledDeltaTime;
//            float u = Mathf.Clamp01(t / splitDuration);
//            leftRT.anchoredPosition = Vector2.Lerp(leftStart, leftEnd, u);
//            rightRT.anchoredPosition = Vector2.Lerp(rightStart, rightEnd, u);
//            yield return null;
//        }


//        t = 0f;
//        var leftCol = leftHalf.color;
//        var rightCol = rightHalf.color;
//        while (t < fadeDuration)
//        {
//            t += Time.unscaledDeltaTime;
//            float u = 1 - Mathf.Clamp01(t / fadeDuration);
//            leftHalf.color = new Color(leftCol.r, leftCol.g, leftCol.b, u);
//            rightHalf.color = new Color(rightCol.r, rightCol.g, rightCol.b, u);
//            yield return null;
//        }


//        leftHalf.gameObject.SetActive(false);
//        rightHalf.gameObject.SetActive(false);
//        leftHalf.color = leftCol;
//        rightHalf.color = rightCol;
//    }
//}
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;


[RequireComponent(typeof(Button))]
public class UIKnifeCut : MonoBehaviour
{
    [Header("")]
    public Image slashImage;
    public Image leftHalf;
    public Image rightHalf;

    [Header("")]
    public float cutSpeed = 2000f;
    public float splitDistance = 20f;
    public float splitDuration = 0.5f;
    public float fadeDuration = 0.3f;

    
    public void PlayCut()
    {
        if (EventSystem.current.currentSelectedGameObject != gameObject)
            return;

        StartCoroutine(CutAndSplit());
    }

    private IEnumerator CutAndSplit()
    {
       
        rightHalf.gameObject.SetActive(false);
        slashImage.gameObject.SetActive(true);

        var slashRT = slashImage.rectTransform;
        var leftRT = leftHalf.rectTransform;
        var rightRT = rightHalf.rectTransform;

       
        Vector2 startPos = slashRT.anchoredPosition;
        startPos.x = leftRT.rect.xMin - slashRT.rect.width;
        slashRT.anchoredPosition = startPos;

        float targetX = leftRT.rect.center.x;
        while (slashRT.anchoredPosition.x < targetX)
        {
            slashRT.anchoredPosition += Vector2.right * cutSpeed * Time.unscaledDeltaTime;
            yield return null;
        }

        
        rightHalf.gameObject.SetActive(true);
        slashImage.gameObject.SetActive(false);

        
        Vector2 leftStart = leftRT.anchoredPosition;
        Vector2 rightStart = rightRT.anchoredPosition;
        Vector2 leftEnd = leftStart + new Vector2(-splitDistance, splitDistance);
        Vector2 rightEnd = rightStart + new Vector2(splitDistance, -splitDistance);

        float t = 0f;
        while (t < splitDuration)
        {
            t += Time.unscaledDeltaTime;
            float u = Mathf.Clamp01(t / splitDuration);
            leftRT.anchoredPosition = Vector2.Lerp(leftStart, leftEnd, u);
            rightRT.anchoredPosition = Vector2.Lerp(rightStart, rightEnd, u);
            yield return null;
        }

        
        t = 0f;
        var leftCol = leftHalf.color;
        var rightCol = rightHalf.color;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            float u = 1 - Mathf.Clamp01(t / fadeDuration);
            leftHalf.color = new Color(leftCol.r, leftCol.g, leftCol.b, u);
            rightHalf.color = new Color(rightCol.r, rightCol.g, rightCol.b, u);
            yield return null;
        }

        
        leftHalf.gameObject.SetActive(false);
        rightHalf.gameObject.SetActive(false);

        
        yield return null;

        
        //var menu = FindObjectOfType<MenuUI>();
        //if (menu != null)
        //    menu.ShowModeSelect();

        SceneManager.LoadScene("Stage_Selection");
    }
}
