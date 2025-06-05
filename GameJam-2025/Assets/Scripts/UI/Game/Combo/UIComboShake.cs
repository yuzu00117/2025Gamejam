using UnityEngine;

public class UIComboShake : MonoBehaviour
{
    [SerializeField] float duration = 0.5f; // シェイクの持続時間
    [SerializeField] float shakeMagnitude = 0.5f; // シェイクの強さ
    [SerializeField] int shakeFrequency = 10; // シェイクの頻度
    private int prevComboCount = -1; // 前回のコンボカウント
    private UIShake uiShake; // UIShakeコンポーネント

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        uiShake = GetComponent<UIShake>();
    }

    private void OnEnable()
    {
        prevComboCount = -1;
    }

    // Update is called once per frame
    void Update()
    {
        if(GamePlayManager.instance.GetComboCount() != prevComboCount) {
            uiShake.StartShake(duration, shakeMagnitude, shakeFrequency);
            prevComboCount = GamePlayManager.instance.GetComboCount();
        }
    }
}
