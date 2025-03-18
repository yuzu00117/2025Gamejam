using UnityEngine;

public class UIResultButton : MonoBehaviour
{
    [SerializeField] private float duration = 0.5f;
    [SerializeField] private float waitTime = 1.0f;
    [SerializeField] private UIResultScore resultScore;
    [SerializeField] private UIScoreInfoFactory scoreInfoFactory;

    private CanvasGroup canvasGroup;
    private float time = 0.0f;
    private bool isStart = false;
    private bool isEnd = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    // Update is called once per frame
    void Update()
    {
        if (resultScore.IsCounting()) return;
        if (!scoreInfoFactory.IsEnd()) return;
        if (isEnd) return;

        if(!isStart) {
            if (time >= waitTime) {
                isStart = true;
                time = 0.0f;
            } else {
                time += Time.unscaledDeltaTime;
            }
            return;
        }

        canvasGroup.alpha = Mathf.Lerp(0.0f, 1.0f, Easing.EaseInQuad(time / duration));

        if (time >= duration) {
            isEnd = true;
            canvasGroup.alpha = 1.0f;
        }

        time += Time.unscaledDeltaTime;
    }
}
