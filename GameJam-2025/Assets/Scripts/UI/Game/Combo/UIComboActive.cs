using UnityEngine;

public class UIComboActive : MonoBehaviour
{
    [SerializeField] Vector3 directionalOffset = new Vector3(5.0f, 0.0f, 0.0f);
    [SerializeField] float comboDuration = 0.5f; // コンボの持続時間
    [SerializeField] float hitStopDuration = 0.1f; // ヒットストップの持続時間
    [SerializeField] float hitStopDurationScale = 0.1f; // ヒットストップ中の時間スケール

    private bool isPrevComboActive = false;
    private bool isComboLerping = false;
    private bool isHitStopActive = false; // ヒットストップがアクティブかどうか
    private float lerpTime = 0f;
    private float hitStopTime = 0f; // ヒットストップの時間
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
                lerpTime = 0f;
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

            // コンボ数が描画されてて前フレームのコンボカウントと違う場合、Lerpを0から開始
            if (comboCount != prevComboCount) {
                lerpTime = 0f;
                prevComboCount = comboCount;

                isHitStopActive = true; // ヒットストップをアクティブにする
                hitStopTime = 0f; // ヒットストップの時間をリセット
                Time.timeScale = hitStopDurationScale; // ヒットストップ中は時間を遅くする
                Time.fixedDeltaTime = 0.02f * hitStopDurationScale; // FixedUpdateの時間も調整
            }

            if (isHitStopActive) {
                if (hitStopTime >= hitStopDuration) {
                    isHitStopActive = false; // ヒットストップを終了
                    Time.timeScale = 1.0f; // 時間を元に戻す
                    Time.fixedDeltaTime = 0.02f; // FixedUpdateの時間も元に戻す
                }

                hitStopTime += Time.unscaledDeltaTime;
            } else { 
                // Lerpの時間を更新
                lerpTime += Time.deltaTime;

                float lerpValue = Mathf.Clamp01(lerpTime / comboDuration);
                transform.position = Vector3.Lerp(startPosition, endPosition, Easing.EaseOutBack(lerpValue));
            }
        }
    }
}
