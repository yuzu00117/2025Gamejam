using UnityEngine;

public class UIResultTitleFade : MonoBehaviour
{
    [SerializeField] private float duration = 0.3f;

    private float fadeTime = 0.0f;
    private bool isEnd = false;

    private Vector3 firstScale;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        firstScale = transform.localScale;

        transform.localScale = new Vector3(0.0f, firstScale.y, firstScale.z);
    }

    // Update is called once per frame
    void Update()
    {
        if(isEnd) return;

        float per = fadeTime / duration;
        transform.localScale = Vector3.Lerp(transform.localScale, firstScale, Easing.EaseInQuart(per));

        fadeTime += Time.unscaledDeltaTime;

        if(per >= 1.0f) {
            isEnd = true;
            transform.localScale = firstScale;
        }
    }
}
