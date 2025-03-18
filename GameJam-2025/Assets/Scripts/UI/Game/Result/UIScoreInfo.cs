using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class UIScoreInfo : MonoBehaviour
{
    private enum State
    {
        Name,
        Count,
        Score,
        None
    }

    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private string countFormat = "x{0}";
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private string scoreFormat = "{0}pt";
    [SerializeField] private float duration = 0.5f;

    public ScoreInfo scoreInfo;

    private TextMeshProUGUI nameText;

    private Color nameFirstColor;
    private Color countFirstColor;
    private Color scoreFirstColor;

    private float time = 0.0f;
    private State state = State.Name;

    private bool isEnd = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nameText = GetComponent<TextMeshProUGUI>();

        nameFirstColor = nameText.color;
        countFirstColor = countText.color;
        scoreFirstColor = scoreText.color;

        nameText.color = new Color(nameFirstColor.r, nameFirstColor.g, nameFirstColor.b, 0.0f);
        countText.color = new Color(countFirstColor.r, countFirstColor.g, countFirstColor.b, 0.0f);
        scoreText.color = new Color(scoreFirstColor.r, scoreFirstColor.g, scoreFirstColor.b, 0.0f);

        nameText.text = scoreInfo.scoreName;
        countText.text = string.Format(countFormat, scoreInfo.GetCount());
        scoreText.text = string.Format(scoreFormat, scoreInfo.score);
    }

    // Update is called once per frame
    void Update()
    {
        switch(state) {
            case State.Name:
                UpdateName();
                break;
            case State.Count:
                UpdateCount();
                break;
            case State.Score:
                UpdateScore();
                break;
            case State.None:
                isEnd = true;
                break;
        }

        time += Time.unscaledDeltaTime;
    }

    private void UpdateName()
    {
        float per = time / duration;
        float alpha = Easing.EaseOutCubic(per);
        nameText.color = new Color(nameFirstColor.r, nameFirstColor.g, nameFirstColor.b, alpha);
        if (per >= 1.0f) {
            time = 0.0f;
            state = State.Score;

            nameText.color = new Color(nameFirstColor.r, nameFirstColor.g, nameFirstColor.b, 1.0f);
        }
    }

    private void UpdateCount()
    {
        float per = time / duration;
        float alpha = Easing.EaseOutCubic(per);
        countText.color = new Color(countFirstColor.r, countFirstColor.g, countFirstColor.b, alpha);
        if (per >= 1.0f) {
            time = 0.0f;
            state = State.None;

            countText.color = new Color(countFirstColor.r, countFirstColor.g, countFirstColor.b, 1.0f);
        }
    }

    private void UpdateScore()
    {
        float per = time / duration;
        float alpha = Easing.EaseOutCubic(per);
        scoreText.color = new Color(scoreFirstColor.r, scoreFirstColor.g, scoreFirstColor.b, alpha);
        if (per >= 1.0f) {
            time = 0.0f;
            state = State.Count;

            scoreText.color = new Color(scoreFirstColor.r, scoreFirstColor.g, scoreFirstColor.b, 1.0f);
        }
    }

    public bool IsEnd()
    {
        return isEnd;
    }

    public int GetTotalScore()
    {
        return scoreInfo.score * scoreInfo.GetCount();
    }
}
