using UnityEngine;

public class UIComboCount : MonoBehaviour
{
    [SerializeField] private float effectDuration = 0.5f; // エフェクトの持続時間
    private int prevComboCount = -1;
    private Material mat;
    private TMPro.TextMeshProUGUI text;
    private bool isEffectActive = false;
    private float effectTime = 0f;
    private UIPop uiPop;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        text = GetComponent<TMPro.TextMeshProUGUI>();
        mat = text.fontMaterial;
        mat.SetFloat("_BlurX", 5.0f);

        uiPop = GetComponent<UIPop>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!GamePlayManager.instance.IsComboActive()) return;

        // コンボカウントが変化したとき
        if(GamePlayManager.instance.GetComboCount() != prevComboCount) {
            prevComboCount = GamePlayManager.instance.GetComboCount();
            text.text = prevComboCount.ToString();

            mat.SetFloat("_BlurX", 5.0f);
            isEffectActive = true;

            uiPop.StartPop(effectDuration);

            Debug.Log("ブラーが有効");
        }

        // エフェクトが有効
        if (isEffectActive) {
            effectTime += Time.deltaTime;

            // エフェクトの持続時間が経過したら
            if (effectTime >= effectDuration) {
                mat.SetFloat("_BlurX", 0.0f);
                isEffectActive = false;
                effectTime = 0f; // エフェクト時間をリセット
                Debug.Log("ブラーが無効");
            } else {
                // エフェクトの強さを徐々に減少
                float blurValue = Mathf.Lerp(5.0f, 0.0f, effectTime / effectDuration);
                mat.SetFloat("_BlurX", blurValue);
                Debug.Log("ブラーの強さ: " + blurValue);
            }
        }
    }

    private void OnDisable()
    {
        // コンボカウントのエフェクトをリセット
        mat.SetFloat("_BlurX", 0.0f);
        isEffectActive = false;
        effectTime = 0f; // エフェクト時間をリセット
        prevComboCount = -1; // コンボカウントをリセット
        text.text = "0"; // テキストもリセット


    }
}
