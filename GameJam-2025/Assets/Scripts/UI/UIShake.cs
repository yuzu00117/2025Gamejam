using UnityEngine;

public class UIShake : MonoBehaviour
{
    private struct ShakeInfo
    {
        public float duration;      // 振動時間
        public float magnitude;     // 振幅
        public float vibrato;       // 振動
        public float randomOffsetX; // ランダムオフセット
        public float randomOffsetY; // ランダムオフセット

        public ShakeInfo(float duration, float magnitude, float vibrato)
        {
            this.duration = duration;
            this.magnitude = magnitude;
            this.vibrato = vibrato;
            this.randomOffsetX = Random.Range(0.0f, 100.0f);
            this.randomOffsetY = Random.Range(0.0f, 100.0f);
        }
    }

    private ShakeInfo shake;
    private Vector3 startPos;
    private bool isShaking = false;
    private float shakeTime = 0.0f;

    [SerializeField] private float uiDuration = 1.0f; // UI振動時間
    [SerializeField] private float uiMagnitude = 20.0f; // UI振動振幅
    [SerializeField] private float uiVibration = 10.0f; // UI振動振動

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        if (!isShaking) return;

        transform.localPosition = GetShakePosition();
        shakeTime += Time.deltaTime;

        if (shakeTime >= shake.duration) {
            isShaking = false;
            transform.localPosition = startPos;
        }
    }

    public void StartShake(float duration, float magnitude, float vibrato)
    {
        if (isShaking) return;

        shake = new ShakeInfo(duration, magnitude, vibrato);
        isShaking = true;
        shakeTime = 0.0f;
        startPos = transform.localPosition;
    }

    private Vector3 GetShakePosition()
    {
        float decay = 1.0f - Mathf.Pow(shakeTime / shake.duration, 2); // 二乗減衰
        float vibratoEffect = shake.vibrato * decay;

        // `magnitude` ではなく `vibratoEffect` を `GetPerlinNoise()` の `speed` に適用
        float randX = shake.magnitude * GetPerlinNoise(shake.randomOffsetX, vibratoEffect, shakeTime);
        float randY = shake.magnitude * GetPerlinNoise(shake.randomOffsetY, vibratoEffect, shakeTime);

        randX = Mathf.Clamp(randX, -shake.magnitude * decay, shake.magnitude * decay);
        randY = Mathf.Clamp(randY, -shake.magnitude * decay, shake.magnitude * decay);

        return startPos + new Vector3(randX, randY, 0);
    }

    private float GetPerlinNoise(float offset, float speed, float time)
    {
        float noise = Mathf.PerlinNoise(offset + time * speed, 0.0f);
        return (noise - 0.5f) * 2.0f;
    }

    // イベントを登録して、プレイヤーがダメージを受けたときに振動を開始する
    private void OnEnable()
    {
        PlayerStatus.OnPlayerDamaged += StartShakeOnDamage;
    }

    // イベントを解除して、プレイヤーがダメージを受けたときに振動を開始しないようにする
    private void OnDisable()
    {
        PlayerStatus.OnPlayerDamaged -= StartShakeOnDamage;
    }

    // プレイヤーがダメージを受けたときに振動を開始する
    private void StartShakeOnDamage()
    {
        Debug.Log("Player damaged, starting UI shake.");
        StartShake(uiDuration, uiMagnitude, uiVibration);
    }
}