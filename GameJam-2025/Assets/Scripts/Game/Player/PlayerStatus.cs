using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using System;

/// <summary>
/// プレイヤーのステータス（体力・能力・状態など）を管理するクラス
/// </summary>
public class PlayerStatus : MonoBehaviour
{
    public enum State
    {
        Idle,      // 通常状態
        Damage,    // ダメージ状態
        Dead       // 死亡状態
    }

    public static event Action OnPlayerDamaged; // プレイヤーがダメージを受けたときに呼び出されるイベント
    
    [Tooltip("１秒間に減少する体力の量を書いてね！")]
    [SerializeField] private float damagePerSecond = 1.0f;

    [SerializeField] private Transform heartUIParent;
    [SerializeField] private UIShake shake;
    [SerializeField] private float uiDuration = 0.5f;
    [SerializeField] private float uiMagnitude = 0.1f;
    [SerializeField] private float uiVibration = 0.1f;

    private float health = 10.0f;
    public float maxHealth = 10.0f;
    public float attackPower = 200.0f;

    private bool isAlive = true;
    private bool healthDecreasedThisFrame = false; // このフレームで体力が減少したかどうか

    private PlayerInputAction inputAction;
    private PlayerAttack playerAttack;

    void Start()
    {
        health = maxHealth;
        playerAttack = GetComponent<PlayerAttack>();

        // 入力初期化とスキル設定
        inputAction = GetComponent<PlayerInputAction>();
    }

    void Update()
    {
        AddTimeDamage(damagePerSecond * Time.deltaTime);
    }

    /// <summary>
    /// 明示的に「体力が減った」ときに呼ぶ
    /// </summary>
    public void NotifyDamageTaken()
    {
        healthDecreasedThisFrame = true;
    }

    /// <summary>
    /// 点滅用のフラグを外部からリセットする
    /// </summary>
    public void ClearHealthDecreaseFlag()
    {
        healthDecreasedThisFrame = false;
    }

    public bool IsHealthDecreasing() => healthDecreasedThisFrame;

    public float GetHealth() => health;

    /// <summary>
    /// プレイヤーがダメージを受ける処理
    /// </summary>
    public void AddDamage(float damage)
    {
        // 攻撃中なら無敵
        if (playerAttack != null && playerAttack.IsAttacking()) return;

        NotifyDamageTaken();
        health -= damage;
        OnPlayerDamaged?.Invoke();

        if (health < 0) health = 0;

        if (health <= 0 && isAlive)
        {
            isAlive = false;
            GameManager.instance.GameOver();
        }
    }

    /// <summary>
    /// 時間経過によるダメージ
    /// </summary>
    private void AddTimeDamage(float damage)
    {
        if (!isAlive || damage <= 0f) return;

        NotifyDamageTaken();
        health -= damage;

        if (health < 0) health = 0;

        if (health <= 0 && isAlive)
        {
            isAlive = false;
            GameManager.instance.GameOver();
        }
    }

    /// <summary>
    /// 体力回復処理
    /// </summary>
    public void AddHealth(float value)
    {
        health += value;
        if (health > maxHealth) health = maxHealth;

        // 回復時はフラグを立てない（点滅させない）
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("EnemyAttack"))
        {
            if (playerAttack != null && playerAttack.IsAttacking()) return;
            AddDamage(1);
        }
    }
}
