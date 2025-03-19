using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIFrameFilter : MonoBehaviour
{
    [SerializeField] private CanvasGroup mainUI;
    [SerializeField] private List<GameObject> uiScores;
    [SerializeField] private Color clearColor;
    [SerializeField] private Color gameoverColor;
    [SerializeField] private float duration = 0.5f;
    [SerializeField] private float mainUIHideDuration = 0.5f;
    [SerializeField, Range(0.0f, 1.0f)] private float activeOtherUI = 0.5f;

    private float time = 0.0f;
    private float mainUITime = 0.0f;
    private bool isEnd = false;
    private bool isHide = true;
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

        mainUITime += Time.unscaledDeltaTime;
        if (mainUITime <= mainUIHideDuration) {
            mainUI.alpha = 1.0f - Easing.EaseOutCubic(mainUITime / mainUIHideDuration);
        } else {
            mainUI.alpha = 0.0f;
        }

        if (per >= activeOtherUI && isHide) {
            foreach (var uiScore in uiScores) {
                uiScore.SetActive(true);
            }

            isHide = false;
        }

        if (per >= 1.0f) {
            isEnd = true;
            Time.timeScale = 0.0f;
            Time.fixedDeltaTime = 0.02f;
            mainUI.gameObject.SetActive(false);
        } else {
            Time.timeScale = 1.0f - Easing.EaseOutCubic(per);
            Time.fixedDeltaTime = 0.02f * Time.timeScale;
        }

        time += Time.unscaledDeltaTime;
    }
}
