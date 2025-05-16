using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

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

    [SerializeField] private Ability ability = Ability.Skip;

    [SerializeField] private Transform heartUIParent;
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private UIShake shake;
    [SerializeField] private float uiDuration = 0.5f;
    [SerializeField] private float uiMagnitude = 0.1f;
    [SerializeField] private float uiVibration = 0.1f;
    [SerializeField] private float uiPopTime = 0.5f;

    private UIPop pop;

    private int health = 3;
    private UIHeart[] hearts;

    private bool isAlive = true;

    private PlayerInputAction inputAction;
    private PlayerAttack playerAttack;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = maxHealth;
        hearts = new UIHeart[maxHealth];

        // ハートの数だけUIHeartを生成
        for (int i = 0; i < maxHealth; i++)
        {
            hearts[i] = heartUIParent.GetChild(i).GetComponent<UIHeart>();
        }




        pop = heartUIParent.GetComponent<UIPop>();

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
        for (int i = 0; i < maxHealth; i++)
        {
            hearts[i].SetColor(GetAbilityColor());
        }
    }

    public void AddDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            health = 0;


            isAlive = false;
            GameManager.instance.GameOver();


        }

        for (int i = 0; i < health; i++)
        {
            hearts[i].SetFull(true);
        }

        for (int i = health; i < maxHealth; i++)
        {
            hearts[i].SetFull(false);
        }

        shake.StartShake(uiDuration, uiMagnitude, uiVibration);
    }

    public void AddHealth(int health)
    {
        this.health += health;

        if (this.health > maxHealth)
        {
            this.health = maxHealth;
        }

        for (int i = 0; i < this.health; i++)
        {
            hearts[i].SetFull(true);
        }

        for (int i = this.health; i < maxHealth; i++)
        {
            hearts[i].SetFull(false);
        }

        pop.StartPop(uiPopTime);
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

            AddDamage(1);
        }
    }

}


