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

    private PlayerController pc;
    private UIPop pop;

    //新追加
    [SerializeField] private GameOverManager gom;
    /////////////////////////////////////////////////////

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
        //新追加
        if (gom == null)
            gom = FindObjectOfType<GameOverManager>();
        //////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ハートの数だけUIHeartを生成
        for (int i = 0; i < maxHealth; i++)
        {
            hearts[i] = heartUIParent.GetChild(i).GetComponent<UIHeart>();
        }

        pc = GetComponent<PlayerController>();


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

        Debug.Log($"🐾 AddDamage 前 health={health}");
        health = Mathf.Max(health - damage, 0);
        Debug.Log($"🐾 AddDamage 后 health={health}");

        //UI追加ハード
        for (int i = 0; i < maxHealth; i++)
            hearts[i].SetFull(i < health);
        shake.StartShake(uiDuration, uiMagnitude, uiVibration);
        if (health == 0 && isAlive)
        {
            Debug.Log("🐾 health=0，调用 ShowGameOver");
            isAlive = false;              // 先关标志，防止重复进来
            if (pc != null) pc.canControll = false;
            gom.ShowGameOver();           // 只调用这一个
        }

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

    //private void OnTriggerEnter(Collider other)
    //{
    //    if (other.CompareTag("EnemyAttack"))
    //    {
    //        // プレイヤーが攻撃中ならダメージを無効化
    //        if (playerAttack != null && playerAttack.IsAttacking())
    //        {
    //            return;
    //        }

    //        AddDamage(1);
    //    }
    //}
    //新追加
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"🐾 碰撞到 {other.name} (tag={other.tag})");
        if (other.CompareTag("EnemyAttack"))
        {
            Debug.Log("🐾 调用 AddDamage");
            AddDamage(1);
        }
    }

    //////////////////////////////////////////////////////
}


