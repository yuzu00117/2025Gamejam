using UnityEngine;

public class UIShowScore : MonoBehaviour
{
    [SerializeField] private ScoreInfo scoreInfo; // スコア情報を格納する変数

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TMPro.TextMeshProUGUI scoreText = GetComponent<TMPro.TextMeshProUGUI>();

        // 0,000形式でスコアを表示
        if (scoreText != null && scoreInfo != null) {
            scoreText.text = scoreInfo.GetCount().ToString("N0");
        } else {
            Debug.LogError("TextMeshProUGUI component or ScoreInfo is not assigned.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
