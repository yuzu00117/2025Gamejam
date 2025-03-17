using UnityEngine;
using UnityEngine.UI;

public class UIFrameFilter : MonoBehaviour
{
    [SerializeField] private Color clearColor;
    [SerializeField] private Color gameoverColor;
    [SerializeField] private float duration = 0.5f;

    private float time = 0.0f;
    private bool isEnd = false;
    private Image image;
    private Color firstColor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        image = GetComponent<Image>();
        firstColor = image.color;
    }

    // Update is called once per frame
    void Update()
    {
        if(isEnd) return;

        Color endColor = GameManager.instance.isGameOver ? gameoverColor : clearColor;

        float per = time / duration;
        image.color = Color.Lerp(firstColor, endColor, Easing.EaseOutSine(per));

        isEnd = per >= 1.0f;

        time += Time.unscaledDeltaTime;
    }
}
