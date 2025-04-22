using UnityEngine;

public abstract class EnemyBasic : MonoBehaviour
{
    public EnemyStatus status;
    public ScoreInfo scoreInfo;
    PlayerStatus player;

    private float health;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        health = status.maxHealth;
        player = GamePlayManager.instance.GetPlayer().GetComponent<PlayerStatus>();
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        Move();
    }

    // 派生クラスに移動処理を任せる（抽象メソッド）
    protected abstract void Move();

    // 敵が削除される直前の処理（必要なら派生クラスでオーバーライド）
    protected virtual void OnDestroy()
    {
        GameManager.instance.AddScore(scoreInfo);


        if (player != null) {
            player.AddHealth(status.healPlayer);
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Attack") {
            AddDamage(status.maxHealth);
        }
    }

    public void AddDamage(float damage)
    {
        health -= damage;

        if (health <= 0.0f) {
            Destroy(gameObject);
        }
    }
}
