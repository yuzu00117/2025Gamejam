using UnityEngine;

public abstract class EnemyBasic : MonoBehaviour
{
    public EnemyStatus status;
    public ScoreInfo scoreInfo;
    PlayerStatus player;

    private float health;
    [SerializeField] protected Mesh sharedMash;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        health = status.maxHealth;
        player = GamePlayManager.instance.GetPlayer().GetComponent<PlayerStatus>();
        //sharedMash = GetComponent<MeshFilter>().sharedMesh;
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


        if (player != null)
        {
            player.AddHealth(status.healPlayer);
        }
        
        // EnemyDestroyNotifierがアタッチされていれば通知
        // エネミーがDestroyされたことを通知する補助コンポーネント。
        // スポナーがエネミーの消滅を検知するために利用。
        var notifier = GetComponent<EnemyDestroyNotifier>();
        if (notifier != null)
        {
            notifier.OnDestroyed?.Invoke();
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Attack")
        {
            //AddDamage(status.)
        }
    }

    public void AddDamage(float damage)
    {
        health -= damage;

        if (health <= 0.0f)
        {
            Destroy(gameObject);
        }
    }

    public virtual Mesh GetMesh()
    {
        if (sharedMash == null)
        {
            sharedMash = GetComponent<MeshFilter>().sharedMesh;
        }

        return sharedMash;
    }

    public PlayerStatus GetPlayerStatus()
    {
        return player;
    }
}
