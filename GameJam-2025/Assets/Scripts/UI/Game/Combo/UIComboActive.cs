using UnityEngine;

public class UIComboActive : MonoBehaviour
{
    [SerializeField] Vector3 directionalOffset = new Vector3(5.0f, 0.0f, 0.0f);
    [SerializeField] float comboDuration = 0.5f; // コンボの持続時間

    private bool isPrevComboActive = false;
    private bool isComboLerping = false;
    private float time = 0f;
    private int prevComboCount = 0;
    private Vector3 startPosition = Vector3.zero;
    private Vector3 endPosition = Vector3.zero;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosition = transform.position;
        endPosition = startPosition + directionalOffset;
    }

    // Update is called once per frame
    void Update()
    {
        // 前フレームと今のコンボの状態が変化していたときに処理する
        if(GamePlayManager.instance.IsComboActive() != isPrevComboActive) {
            isPrevComboActive = GamePlayManager.instance.IsComboActive();

            // 子オブジェクトのアクティブ状態を切り替える
            foreach (Transform child in transform) {
                child.gameObject.SetActive(isPrevComboActive);
            }

            // コンボがアクティブになったときに、Lerpの開始
            if (isPrevComboActive) {
                time = 0f;
                prevComboCount = -1;
                isComboLerping = true;
            } else {
                isComboLerping = false;
            }
        }

        // Lerp中のとき
        if (isPrevComboActive && isComboLerping) {
            // コンボのカウントを取得
            int comboCount = GamePlayManager.instance.GetComboCount();

            // 前フレームのコンボカウントと違う場合、Lerpを開始
            if (comboCount != prevComboCount) {
                time = 0f;
                prevComboCount = comboCount;
            }

            // Lerpの時間を更新
            time += Time.deltaTime;

            float lerpValue = Mathf.Clamp01(time / comboDuration);
            transform.position = Vector3.Lerp(startPosition, endPosition, Easing.EaseOutBack(lerpValue));
        }
    }
}
