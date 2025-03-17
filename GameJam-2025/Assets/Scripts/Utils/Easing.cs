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
}
