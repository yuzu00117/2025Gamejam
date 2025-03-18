using System.Collections.Generic;
using UnityEngine;

public class UIScoreInfoFactory : MonoBehaviour
{
    private enum State
    {
        Do,
        Wait,
        None
    }

    [SerializeField] private UIResultPanel uiResultPanel;
    [SerializeField] private GameObject uiScoreInfoPrefab;
    [SerializeField] private UIResultScore uiResultScore;

    private UIScoreInfo currentInfo;
    private GameManager gameManager;
    private List<ScoreInfo> uiScoreInfos;
    private int factoryCount = 0;
    private State state = State.Do;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameManager.instance;
        uiScoreInfos = gameManager.GetScores();
    }

    // Update is called once per frame
    void Update()
    {
        if(!uiResultPanel.IsEnd()) return;
        if (factoryCount >= uiScoreInfos.Count) return;

        switch (state) {
            case State.Do:
                DoUpdate();
                break;

            case State.Wait:
                WaitUpdate();
                break;

            default:
                break;
        }
    }

    private void DoUpdate()
    {
        GameObject obj = Instantiate(uiScoreInfoPrefab, transform);
        obj.transform.parent = transform;

        currentInfo = obj.GetComponent<UIScoreInfo>();
        currentInfo.scoreInfo = uiScoreInfos[factoryCount];

        state = State.Wait;
    }

    private void WaitUpdate()
    {
        if (currentInfo.IsEnd()) {
            state = State.Do;
            uiResultScore.AddScore(currentInfo.GetTotalScore());
            factoryCount++;
        }
    }

    public bool IsEnd()
    {
        return factoryCount >= uiScoreInfos.Count;
    }
}
