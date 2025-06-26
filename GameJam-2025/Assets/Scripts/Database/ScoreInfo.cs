using UnityEngine;

[CreateAssetMenu(fileName = "ScoreInfo", menuName = "GameManager/ScoreInfo")]
public class ScoreInfo : ScriptableObject
{
    public string scoreName = "基本スコア";            // スコア名
    public int score = 100;                          // スコア
    public bool isPublic = true;                     // ボーナススコアかどうか


    private int count = 0;

    private void OnEnable()
    {
        ResetCount();
    }

    public void ResetCount()
    {
        count = 0;
    }

    public void AddCount()
    {
        count++;
    }

    public void SetCount(int value)
    {
        count = value;
    }

    public int GetCount()
    {
        return count;
    }
}
