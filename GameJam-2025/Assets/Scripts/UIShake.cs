using UnityEngine;

public class UIShake : MonoBehaviour
{
    private struct ShakeInfo
    {
        public float duration;      // 振動時間
        public float magnitude;     // 振幅
        public float vibrato;     // 振動
        public float randomOffsetX;  // ランダムオフセット
        public float randomOffsetY;  // ランダムオフセット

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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (!isShaking) return;

        // 位置の更新
        transform.position = GetShakePosition();

        // 時間の更新
        shakeTime += Time.deltaTime;

        // 時間がすぎてたら振動終了
        if (shakeTime >= shake.duration) {
            isShaking = false;
            transform.position = startPos;
        }
    }

    public void StartShake(float duration, float magnitude, float vibration)
    {
        shake = new ShakeInfo(duration, magnitude, vibration);
        isShaking = true;
        shakeTime = 0.0f;
    }

    private Vector3 GetShakePosition()
    {
        // ランダムに座標を取得
        float randX = shake.magnitude * GetPerlinNoise(shake.randomOffsetX, shake.magnitude, shakeTime);
        float randY = shake.magnitude * GetPerlinNoise(shake.randomOffsetY, shake.magnitude, shakeTime);

        // 振動を減衰させる
        float vibrato = shake.vibrato;
        float rate = 1.0f - (shakeTime / shake.duration) * (shakeTime / shake.duration);

        vibrato *= rate;

        randX = Mathf.Clamp(randX, -vibrato, vibrato);
        randY = Mathf.Clamp(randY, -vibrato, vibrato);

        // 座標を返す
        Vector3 pos = startPos;
        pos.x += randX;
        pos.y += randY;

        return pos;
    }

    private float GetPerlinNoise(float offset, float speed, float time)
    {
        float noise = Mathf.PerlinNoise(offset + time * speed, 0.0f);

        return (noise - 0.5f) * 2.0f;
    }
}
