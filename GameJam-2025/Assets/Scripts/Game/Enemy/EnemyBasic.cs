using UnityEngine;

using CriWare; // CRIWARE名前空間

public abstract class EnemyBasic : MonoBehaviour
{
    public EnemyStatus status;
    public ScoreInfo scoreInfo;
    PlayerStatus player;

    public string cueSheetName = "Attack_Random_02"; // 自分のCueSheet名
    public string attackCueName = "Attack_Random";  // 攻撃時のSE名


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
        //GameManager.instance.AddScore(scoreInfo);
        GamePlayManager.instance.AddCombo();


        if (player != null)
        {
            player.AddHealth(status.healPlayer);
        }
        
        // EnemyDestroyNotifier���A�^�b�`����Ă���Βʒm
        // �G�l�~�[��Destroy���ꂽ���Ƃ�ʒm����⏕�R���|�[�l���g�B
        // �X�|�i�[���G�l�~�[�̏��ł����m���邽�߂ɗ��p�B
        var notifier = GetComponent<EnemyDestroyNotifier>();
        if (notifier != null)
        {
            notifier.OnDestroyed?.Invoke();
        }
        
        AttackSE();
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Attack")
        {
            //AddDamage(status.)
        }
    }

    private void AttackSE()
    {
        Debug.Log("Player Attack!");

        CriAtomSource atomSource = GetComponent<CriAtomSource>();
        if (atomSource != null)
        {

            Debug.Log($"[SE DEBUG] cueSheet = '{cueSheetName}', cueName = '{attackCueName}'");
            // 別オブジェクトを生成して再生する
            GameObject seObject = new GameObject("TempSE");
            var newSource = seObject.AddComponent<CriAtomSource>();
            newSource.cueSheet = cueSheetName;
            newSource.Play(attackCueName);

            Destroy(seObject, 2.0f); // 2秒後にSEオブジェクトを破棄
        }
        else
        {
            Debug.LogWarning("CriAtomSourceがアタッチされていません。");
        }
    }

    public void AddDamage(float damage)
    {
        health -= damage;
        GamePlayManager.instance.AddTotalEnemyDamage(damage);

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

    // health が 0 以下じゃなかったら true を返す
    public bool IsAlive()
    {
        return health > 0.0f;
    }
}
