using System;
using UnityEngine;

public class GamePlayManager : MonoBehaviour
{
    static public GamePlayManager instance { private set; get; }
    [SerializeField] private Transform player;

    private bool isComboActive = false; // コンボが有効かどうか
    private int comboCount = 0; // コンボのカウント
    private int prevComboCount = 0; // 前のコンボのカウント
    private float comboTimer = 0f; // コンボのタイマー
    private int maxComboCount = 0; // 最大コンボ数
    private float totalEnemyDamege = 0f; // 的に与えたダメージの合計

    private float sumDamage = 0; // 合計ダメージ

    [SerializeField] private float comboDuration = 2f; // コンボの持続時間
    public event Action OnAddCombo; // コンボが追加されたときのイベント

    private void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        ComboUpdate();
    }

    public Transform GetPlayer()
    {
        return player;
    }

    public void AddCombo()
    {
        // コンボが有効で持続時間内だったらカウント
        if (isComboActive && comboTimer <= comboDuration) {
            comboCount++;
            comboTimer = 0f;
        } else {
            // コンボが無効だったらリセット
            isComboActive = true;
            comboCount = 1;
        }

        // 最大コンボ数を更新
        if (comboCount > maxComboCount) {
            maxComboCount = comboCount;
        }

        OnAddCombo?.Invoke(); // コンボが追加されたときのイベントを呼び出す
    }

    public int GetComboCount()
    {
        return comboCount;
    }

    public bool IsComboActive()
    {
        return isComboActive;
    }

    private void ComboUpdate()
    {
        if (!isComboActive) return;

        comboTimer += Time.deltaTime;

        // コンボの持続時間を超えたらリセット
        if (comboTimer > comboDuration) {
            isComboActive = false;
            prevComboCount = comboCount;
            comboCount = 0;
            comboTimer = 0f;
            Debug.Log("コンボ終了: " + prevComboCount);
        }
    }

    public int GetMaxComboCount()
    {
        return maxComboCount;
    }

    public void AddTotalEnemyDamage(float damage)
    {
        sumDamage += damage;
    }

    public float GetTotalEnemyDamage()
    {
        return sumDamage;
    }
}
