using TMPro;
using UnityEngine;

public class UIScore : MonoBehaviour
{
    [SerializeField] private float targetAddScoreTime = 0.5f;
    [SerializeField] private string scoreFormat = "{0: #,0000000}";

    private TextMeshProUGUI text;
    private GameManager gameManager;

    private float addScoreTime;
    private float targetScore;
    private float firstScore;
    private float currentScore;
    private bool isAddingScore = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        gameManager = GameManager.instance;

        currentScore = gameManager.score;
        targetScore = gameManager.score;
        firstScore = gameManager.score;
        addScoreTime = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if(!isAddingScore) {
            text.text = string.Format(scoreFormat, currentScore);

        } else {
            addScoreTime += Time.deltaTime;
            currentScore = Mathf.Lerp(firstScore, targetScore, addScoreTime / targetAddScoreTime);
            text.text = string.Format(scoreFormat, currentScore);

            if (addScoreTime >= targetAddScoreTime) {
                isAddingScore = false;
                currentScore = targetScore;
            }
        }

        // テキスト側とGameManager側のスコアが異なる場合、スコアを加算する
        if (!isAddingScore && currentScore != gameManager.score) {
            addScoreTime = 0;
            firstScore = currentScore;
            targetScore = (float)gameManager.score;
            isAddingScore = true;
        } else if(currentScore != gameManager.score) {
            firstScore = currentScore;
            targetScore = (float)gameManager.score;
            addScoreTime = 0;
        }
    }
}
