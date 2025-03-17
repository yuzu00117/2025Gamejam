using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    public int score { get; private set; }          // スコア
    public bool isGameOver { get; private set; }    // ゲームオーバーかどうか
    public bool isEnd { get; private set; }         // ゲーム終了かどうか


    [SerializeField] private List<ScoreInfo> scores = new List<ScoreInfo>();

    private void Awake()
    {
        if (instance == null) {
            instance = this;
            DontDestroyOnLoad(gameObject);
        } else {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddScore(ScoreInfo score)
    {
        if (isGameOver) {
            return;
        }

        if (score.isPublic) {
            this.score += score.score;
        }

        score.AddCount();
    }

    private void Reset()
    {
        score = 0;
        isGameOver = false;
        isEnd = false;

        foreach (var score in scores) {
            score.ResetCount();
        }
    }

    public void GameStart()
    {
        Reset();
    }

    public void GameOver()
    {
        if (isEnd) return;

        isGameOver = true;
        isEnd = true;
    }

    public void GameEnd()
    {
        isEnd = true;
    }

    public List<ScoreInfo> GetScores()
    {
        return scores;
    }
}
