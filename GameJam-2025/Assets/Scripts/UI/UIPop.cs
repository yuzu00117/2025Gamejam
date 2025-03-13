using UnityEngine;

public class UIPop : MonoBehaviour
{
    [SerializeField] private float popSize = 2.0f;

    private float popMaxTime = 0.5f;
    private float popTime = 0.0f;
    private bool isPopping = false;
    private Vector3 firstScale;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        firstScale = transform.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        if (!isPopping) return;

        float halfPopMaxTime = popMaxTime * 0.5f;

        // ポップアップ処理
        if (popTime < halfPopMaxTime) {
            float easeIn = (popTime / halfPopMaxTime) * (popTime / halfPopMaxTime);
            transform.localScale = Vector3.Lerp(firstScale, firstScale * popSize, easeIn);
        } else {
            float easeOut = ((popMaxTime - popTime) / halfPopMaxTime) * ((popMaxTime - popTime) / halfPopMaxTime);
            transform.localScale = Vector3.Lerp(firstScale, transform.localScale, easeOut);
        }

        popTime += Time.deltaTime;

        // 初期化処理
        if (popTime >= popMaxTime) {
            isPopping = false;
            transform.localScale = firstScale;
        }
    }

    public void StartPop(float popTime)
    {
        popMaxTime = popTime;
        isPopping = true;
        this.popTime = 0.0f;
    }
}
