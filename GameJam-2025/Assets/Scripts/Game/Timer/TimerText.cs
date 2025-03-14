using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class TimerText : MonoBehaviour
{
    [SerializeField] private AudioClip warningSound;
    [SerializeField] private float shakeInterval = 1.0f;
    [SerializeField] private float shakeMagnitude = 3.0f;
    [SerializeField] private float shakeVibration = 10.0f;
    [SerializeField] private float shakeDuration = 0.5f;

    [SerializeField] private float warningTime = 10;
    [SerializeField] private Color warningColor = Color.red;

    private AudioSource audio;
    private GameTimer gameTimer;
    private Text text;
    private UIShake uiShake;
    private UIPop uiPop;
    private Color defaultColor;
    private float prevShakeTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameTimer = GameTimer.instance;
        text = GetComponent<Text>();
        uiShake = GetComponent<UIShake>();
        uiPop = GetComponent<UIPop>();
        audio = GetComponent<AudioSource>();

        defaultColor = text.color;
        prevShakeTime = gameTimer.timeRemaining;
    }

    // Update is called once per frame
    void Update()
    {
        text.text = string.Format("{0:00}", Mathf.Ceil(gameTimer.timeRemaining));

        if (gameTimer.timeRemaining <= warningTime) {
            float shakeTime = gameTimer.timeRemaining;

            text.color = warningColor;

            // シェイクの間隔を経過したらシェイク開始
            if (prevShakeTime - shakeTime >= shakeInterval) {
                // シェイク開始
                uiShake.StartShake(shakeDuration, shakeMagnitude, shakeVibration);
                uiPop.StartPop(shakeDuration);

                // サウンド再生
                //audio.PlayOneShot(warningSound);

                prevShakeTime = shakeTime;
            }

        } else {
            text.color = defaultColor;
        }
    }
}
