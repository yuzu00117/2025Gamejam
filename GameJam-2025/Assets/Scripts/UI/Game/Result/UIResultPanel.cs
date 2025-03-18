using UnityEngine;

public class UIResultPanel : MonoBehaviour
{
    [SerializeField] private float duration = 1.5f;
    [SerializeField] private float waitTime = 1.0f;

    private Vector3 firstScale;
    private bool isStart = false;
    private bool isEnd = false;
    private float time = 0.0f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        firstScale = transform.localScale;
        transform.localScale = Vector3.zero;
    }

    // Update is called once per frame
    void Update()
    {
        if(isEnd) return;

        if (!isStart) {
            if (time >= waitTime) {
                isStart = true;
                time = 0.0f;
            } else {
                time += Time.unscaledDeltaTime;
            }

            return;
        }

        float per = time / duration;

        float scaleFactor = Easing.EaseOutBack(per);
        transform.localScale = firstScale * scaleFactor;

        if (per >= 1.0f) {
            isEnd = true;
            transform.localScale = firstScale;
        }

        time += Time.unscaledDeltaTime;
    }

    public bool IsEnd()
    {
        return isEnd;
    }
}
