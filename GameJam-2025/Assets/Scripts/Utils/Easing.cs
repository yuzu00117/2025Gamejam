using UnityEngine;

public class Easing
{
    public static float EaseInSine(float t) => 1.0f - Mathf.Cos(t * Mathf.PI * 0.5f);
    public static float EaseOutSine(float t) => Mathf.Sin(t * Mathf.PI * 0.5f);
    public static float EaseInOutSine(float t) => -0.5f * (Mathf.Cos(Mathf.PI * t) - 1.0f);

    public static float EaseInQuad(float t) => t * t;
    public static float EaseOutQuad(float t) => t * (2 - t);
    public static float EaseInOutQuad(float t) => t < 0.5f ? 2 * t * t : -1 + (4 - 2 * t) * t;

    public static float EaseInCubic(float t) => t * t * t;
    public static float EaseOutCubic(float t) => 1 + (--t) * t * t;
    public static float EaseInOutCubic(float t) => t < 0.5f ? 4 * t * t * t : (t - 1) * (2 * t - 2) * (2 * t - 2) + 1;

    public static float EaseInQuart(float t) => t * t * t * t;
    public static float EaseOutQuart(float t) => 1 - (--t) * t * t * t;
    public static float EaseInOutQuart(float t) => t < 0.5f ? 8 * t * t * t * t : 1 - 8 * (--t) * t * t * t;

    public static float EaseInQuint(float t) => t * t * t * t * t;
    public static float EaseOutQuint(float t) => 1 + (--t) * t * t * t * t;
    public static float EaseInOutQuint(float t) => t < 0.5f ? 16 * t * t * t * t * t : 1 + 16 * (--t) * t * t * t * t;

    public static float EaseInExpo(float t) => t == 0 ? 0 : Mathf.Pow(2, 10 * (t - 1));
    public static float EaseOutExpo(float t) => t == 1 ? 1 : 1 - Mathf.Pow(2, -10 * t);
    public static float EaseInOutExpo(float t) =>
        t == 0 ? 0 :
        t == 1 ? 1 :
        t < 0.5f ? Mathf.Pow(2, 10 * (2 * t - 1)) * 0.5f : (2 - Mathf.Pow(2, -10 * (2 * t - 1))) * 0.5f;

    public static float EaseInCirc(float t) => 1 - Mathf.Sqrt(1 - t * t);
    public static float EaseOutCirc(float t) => Mathf.Sqrt(1 - (--t) * t);
    public static float EaseInOutCirc(float t) =>
        t < 0.5f ? (1 - Mathf.Sqrt(1 - 4 * t * t)) * 0.5f : (Mathf.Sqrt(1 - (t * 2 - 2) * (t * 2 - 2)) + 1) * 0.5f;

    public static float EaseInBack(float t)
    {
        const float c1 = 1.70158f;
        return t * t * ((c1 + 1) * t - c1);
    }

    public static float EaseOutBack(float t)
    {
        const float c1 = 1.70158f;
        return 1 + (--t) * t * ((c1 + 1) * t + c1);
    }

    public static float EaseInOutBack(float t)
    {
        const float c1 = 1.70158f * 1.525f;
        return t < 0.5f
            ? (t * 2) * (t * 2) * ((c1 + 1) * t * 2 - c1) * 0.5f
            : (1 + (--t * 2) * t * 2 * ((c1 + 1) * t * 2 + c1)) * 0.5f;
    }

    public static float EaseInElastic(float t) => t == 0 ? 0 : t == 1 ? 1 : -Mathf.Pow(2, 10 * (t - 1)) * Mathf.Sin((t - 1.1f) * 10 * Mathf.PI);
    public static float EaseOutElastic(float t) => t == 0 ? 0 : t == 1 ? 1 : Mathf.Pow(2, -10 * t) * Mathf.Sin((t - 0.1f) * 10 * Mathf.PI) + 1;
    public static float EaseInOutElastic(float t) => t == 0 ? 0 : t == 1 ? 1 : t < 0.5f ? -0.5f * Mathf.Pow(2, 10 * (2 * t - 1)) * Mathf.Sin((2 * t - 1.1f) * 10 * Mathf.PI) : 0.5f * Mathf.Pow(2, -10 * (2 * t - 1)) * Mathf.Sin((2 * t - 1.1f) * 10 * Mathf.PI) + 1;

    public static float EaseInBounce(float t) => 1 - EaseOutBounce(1 - t);
    public static float EaseOutBounce(float t)
    {
        const float n1 = 7.5625f;
        const float d1 = 2.75f;
        if (t < 1 / d1) return n1 * t * t;
        else if (t < 2 / d1) return n1 * (t -= 1.5f / d1) * t + 0.75f;
        else if (t < 2.5 / d1) return n1 * (t -= 2.25f / d1) * t + 0.9375f;
        else return n1 * (t -= 2.625f / d1) * t + 0.984375f;
    }
    public static float EaseInOutBounce(float t) => t < 0.5f ? (1 - EaseOutBounce(1 - 2 * t)) * 0.5f : (1 + EaseOutBounce(2 * t - 1)) * 0.5f;
}
