using System;
using Unity.VisualScripting;
using UnityEngine;

public class Boss_GhostEnetmy : EnemyBasic
{
    enum State
    {Move,Stop }//エネミーの移動状態

    public float discoveryDistance = 10.0f; // 発見距離
    public float reExplorationDistance = 20.0f; // 再探索距離
    public float lookSpeed = 0.5f; // 視線の向き
    public float explorationFov = 60.0f;        // 敵がプレイヤーを発見する角度

    private State state = State.Move;
    private Transform playerTransform = null;        // プレイヤーのTransform
    private Rigidbody rb = null;
    private GameObject player;
    private bool Ishit = false;

    void Start()
    {
        base.Start();
        playerTransform = GamePlayManager.instance.GetPlayer().transform;
        player = GameObject.FindGameObjectWithTag("Player");
        rb = GetComponent<Rigidbody>();

        // 敵のラインスクリプトを取得
        EnemyLine enemyLine = GetComponent<EnemyLine>();
    }

    protected override void Move()
    {
        switch(state)
        {
            case State.Move:
                break;
            
            case State.Stop:
                break;
        }

        Vector3 toPlayer = playerTransform.position - transform.position;
        Quaternion quat = Quaternion.LookRotation(toPlayer) * Quaternion.Euler(0.0f, -90.0f, 0.0f);
    }

    private void FixedUpdate()
    {
        switch (state)
        {
            case State.Move:
                ProvePlayer();
                break;
            case State.Stop:
                break;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player")) // プレイヤーにあたったら
        {
            GetPlayerStatus().AddDamage(status.attackPower * Time.fixedDeltaTime * 5);
            playerTransform.GetComponent<PlayerController>().KnokBack(rb.linearVelocity.normalized * 20);
            
            //playerTransform.GetComponent<Rigidbody>().AddForce(-Vector3.right * 10, ForceMode.Impulse);
            //AddForce(-Vector3.right * 10,ForceMode.Impulse)
            //rb.AddForce(-Vector3.right * 10, ForceMode.Impulse);
        }
    }

    private void ProvePlayer()
    {
        Vector3 toPlayer = playerTransform.position - transform.position;
        Vector3 desiredVelocity = toPlayer.normalized *status.moveSpeed;
        Vector3 streering = desiredVelocity - rb.linearVelocity;

        //// streeringを距離に応じて減衰
        //float distance = toPlayer.magnitude;
        //float attenuation = Mathf.Clamp01(distance / discoveryDistance);
        
        Vector3 acce = streering;
        rb.AddForce(acce, ForceMode.VelocityChange);//acce = 
        rb.AddForce(Vector3.up * Mathf.Sin(Time.time*4) * 50);



        // プレイヤーとの距離が近くなったら攻撃状態に遷移
        //if (distance < discoveryDistance)
        //{
        //    state = State.Attack;
        //    rb.linearVelocity = Vector3.zero; // 移動を止める
        //    Time.FixeddeltaTime * ダメージ数
        //GetPlayerStatus().AddDamage(status.attackPower * Time.fixedDeltaTime);
        //}


    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created


    // Update is called once per frame
}
