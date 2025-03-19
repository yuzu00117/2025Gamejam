using UnityEngine;
using UnityEngine.UI;

public class UIFade : MonoBehaviour
{
    enum FadeType
    {
        In,
        Out
    }

    [SerializeField] private float duration = 0.5f;
    [SerializeField] private FadeType fadeType = FadeType.In;
    [SerializeField] private Color startColor;
    [SerializeField] private Color endColor;
    [SerializeField] private bool isStart = false;

    private Image image;
    private float time = 0.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        image = GetComponent<Image>();
        time = 0.0f;
    }

    // Update is called once per frame
    void Update()
    {
        if(!isStart) return;

        time += Time.unscaledDeltaTime;

        if (time > duration) {
            time = 0.0f;
            isStart = false;
            image.color = fadeType == FadeType.In ? endColor : startColor;

            return;
        }

        float per = time / duration;
        image.color = Color.Lerp(
            fadeType == FadeType.In ? startColor : endColor, 
            fadeType == FadeType.In ? endColor : startColor, 
            Easing.EaseOutSine(per));
    }

    public void StartFade()
    {
        isStart = true;
        time = 0.0f;
    }

    public bool IsEnd()
    {
        return !isStart;
    }
}
