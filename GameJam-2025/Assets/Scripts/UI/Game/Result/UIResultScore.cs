using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.DualShock.LowLevel;

public class UIResultScore : MonoBehaviour
{
    [SerializeField] string scoreTextFormat = "Score:{0: #,0000000}";
    [SerializeField] private float duration = 1.0f;

    private TextMeshProUGUI scoreText;

    private bool isCounting = false;
    private float time = 0.0f;
    private int score = 0;
    private int targetScore = 0;
    private int firstScore = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isCounting) {
            time += Time.unscaledDeltaTime;
            float tempScore = Mathf.Lerp(firstScore, targetScore, time / duration);
            score = Mathf.RoundToInt(tempScore);

            scoreText.text = string.Format(scoreTextFormat, score);

            isCounting = time < duration;
        } else {
            scoreText.text = string.Format(scoreTextFormat, targetScore);
        }
    }

    public void AddScore(int score)
    {
        firstScore = this.score;
        targetScore += score;
        
        isCounting = true;
        time = 0.0f;
    }

    public bool IsCounting()
    {
        return isCounting;
    }

}
