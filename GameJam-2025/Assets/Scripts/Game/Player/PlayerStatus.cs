using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using System;

public class PlayerStatus : MonoBehaviour
{
    public enum State
    {
        Idle,
        Damage,
        Dead,
    }

    public enum Ability
    {
        None,
        Skip,           // スキップ効果
        Rewind,         // 巻き戻し効果
        Pause,          // 一時停止効果
    }

    public static event Action OnPlayerDamaged; // プレイヤーがダメージを受けたときに呼び出されるイベント
    
    [Tooltip("１秒間に減少する体力の量を書いてね！")]
    [SerializeField] private float damagePerSecond = 1.0f; // 1秒間に減少する体力の量

    [SerializeField] private Ability ability = Ability.Skip;

    [SerializeField] private Transform heartUIParent;
    [SerializeField] private UIShake shake;
    [SerializeField] private float uiDuration = 0.5f;
    [SerializeField] private float uiMagnitude = 0.1f;
    [SerializeField] private float uiVibration = 0.1f;

    private float health = 10.0f;
    public float maxHealth = 10.0f;
    public float attackPower = 200.0f; // 攻撃力

    private bool isAlive = true;

    private PlayerInputAction inputAction;
    private PlayerAttack playerAttack;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = maxHealth;

        playerAttack = GetComponent<PlayerAttack>();

        // プレイヤーの入力アクションの初期化処理
        inputAction = GetComponent<PlayerInputAction>();
        inputAction.inputActions.Player.AbilitySkip.performed += (context) => { SetAbility(Ability.Skip); };
        inputAction.inputActions.Player.AbilityRewind.performed += (context) => { SetAbility(Ability.Rewind); };
        inputAction.inputActions.Player.AbilityPause.performed += (context) => { SetAbility(Ability.Pause); };
    }

    // Update is called once per frame
    void Update()
    {
        AddTimeDamage(damagePerSecond * Time.deltaTime);
    }

    // プレイヤーがダメージを受ける処理
    public void AddDamage(float damage)
    {
        // プレイヤーが攻撃中ならダメージを無効化
        if (playerAttack != null && playerAttack.IsAttacking())
        {
            return;
        }
        else
        {
            health -= damage;
            // HPが減少したらUIを揺らす
            OnPlayerDamaged?.Invoke();
        }

        // HPが0未満になったら0に設定
        if (health < 0)
        {
            health = 0;
        }

        //　HPが0になったらゲームオーバー
        if (health <= 0 && isAlive)
        {
            isAlive = false;
            GameManager.instance.GameOver();
        }
    }

    // 時間経過によって受けるダメージ処理
    private void AddTimeDamage(float damage)
    {
        // 死亡済み or 無効なダメージは無視
        if (!isAlive || damage <= 0f) return;

        // ダメージを受ける
        health -= damage;

        // HPが0未満になったら0に設定
        if (health < 0)
        {
            health = 0;
        }

        // HPが0になったらゲームオーバー
        if (health <= 0 && isAlive)
        {
            isAlive = false;
            GameManager.instance.GameOver();
        }
    }


    public void AddHealth(float health)
    {
        this.health += health;

        if (this.health > maxHealth)
        {
            this.health = maxHealth;
        }
    }

    public Ability GetAbility()
    {
        return ability;
    }

    public void SetAbility(Ability ability)
    {
        if (playerAttack.IsAttacking()) return;

        this.ability = ability;
    }

    public Color GetAbilityColor()
    {
        switch (ability)
        {
            case Ability.Skip:
                return new Color(1.0f, 0.0f, 0.0f);
            case Ability.Rewind:
                return new Color(0.0f, 0.0f, 1.0f);
            case Ability.Pause:
                return new Color(1.0f, 1.0f, 0.0f);
            default:
                return new Color(0.0f, 0.0f, 0.0f);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("EnemyAttack"))
        {
            // プレイヤーが攻撃中ならダメージを無効化
            if (playerAttack != null && playerAttack.IsAttacking())
            {
                return;
            }

            // ダメージを受ける
            AddDamage(1);
        }
    }

    public float GetHealth()
    {
        return health;
    }
}


