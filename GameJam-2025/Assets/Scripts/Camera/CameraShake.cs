using UnityEngine;

public class CameraShake : MonoBehaviour
{
    private struct ShakeInfo
    {
        public float duration;      // êUìÆéûä‘
        public float magnitude;     // êUïù
        public float vibrato;       // êUìÆ
        public float randomOffsetX; // ÉâÉìÉ_ÉÄÉIÉtÉZÉbÉg
        public float randomOffsetY; // ÉâÉìÉ_ÉÄÉIÉtÉZÉbÉg

        public ShakeInfo(float duration, float magnitude, float vibrato)
        {
            this.duration = duration;
            this.magnitude = magnitude;
            this.vibrato = vibrato;
            randomOffsetX = Random.Range(0.0f, 100.0f);
            randomOffsetY = Random.Range(0.0f, 100.0f);
        }
    }

    private ShakeInfo shake;
    private Vector3 startPos;
    private bool isShaking = false;
    private float shakeTime = 0.0f;

    [SerializeField] private float uiDuration = 1.0f; // UIêUìÆéûä‘
    [SerializeField] private float uiMagnitude = 20.0f; // UIêUìÆêUïù
    [SerializeField] private float uiVibration = 10.0f; // UIêUìÆêUìÆ

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        if (!isShaking) return;

        transform.localPosition = GetShakePosition();
        shakeTime += Time.unscaledDeltaTime;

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
        float decay = 1.0f - Mathf.Pow(shakeTime / shake.duration, 2); // ìÒèÊå∏êä
        float vibratoEffect = shake.vibrato * decay;

        // `magnitude` Ç≈ÇÕÇ»Ç≠ `vibratoEffect` Ç `GetPerlinNoise()` ÇÃ `speed` Ç…ìKóp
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
}
