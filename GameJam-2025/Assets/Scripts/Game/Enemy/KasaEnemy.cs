//using System;
using Unity.VisualScripting;
using UnityEngine;
using static KasaEnemy;

public class KasaEnemy : EnemyBasic
{
    public enum Kasa_State //状態
    { 
        Stay, 
        Move,
        Attack 
    }

    private GameObject player;
    private Transform playerTransform;
    private Rigidbody rb;
    [SerializeField] private Animator anim;
    public bool isOnGround = false;
    public bool isJumping = false;

    [SerializeField] private float groundRayDistance = 0.5f;
    [SerializeField] private float JumpHeight = 1.0f;
    [SerializeField] private float SearchRange = 1.0f;
    [SerializeField] private float FallingGravity = -1.0f;
    
    private float MoveTime = 0.0f;
    [SerializeField] private float MoveCoolTime = 1.0f;

    private Kasa_State kasa_state = Kasa_State.Stay;

    Vector3 Transform_old;

    private int enemyLayer;
    private int dashPlatformLayer;

    WeakPointEnemy weakPointEnemy;

    void Start()
    {
        base.Start();
        player = GameObject.FindGameObjectWithTag("Player");
        playerTransform= player.transform;
        rb = GetComponent<Rigidbody>();
        weakPointEnemy = GetComponent<WeakPointEnemy>();
        enemyLayer = LayerMask.NameToLayer("Enemy");
        dashPlatformLayer = LayerMask.NameToLayer("OneWayPlatform"); 
    }

    protected override void Move()
    {
        // Z軸の移動を禁止
        transform.position = new Vector3(transform.position.x, transform.position.y, 0.0f);
    }

    
    private void FixedUpdate()
    {
       
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, groundRayDistance))
        {
            // 地面にいる
            if (hit.collider.tag == "Ground") 
            {
                isOnGround = true;
            }

        }
        else
        {
            // 地面にいない
            isOnGround = false;
        }

        switch (kasa_state)
        {
            case Kasa_State.Stay:


                weakPointEnemy.enabled = false;
               
                

                Physics.gravity = new Vector3(0.0f, -9.81f, 0.0f);
                
                if (isOnGround)
                {
                    MoveTime += Time.deltaTime;
                    if (MoveTime >= MoveCoolTime)
                    {
                        Vector3 toPlayer = playerTransform.position - transform.position;
                        if (toPlayer.magnitude > SearchRange)
                        {
                            anim.Play("Default", 0, 0.0f);
                            anim.speed = 0.0f;

                            kasa_state = Kasa_State.Move;
                        }
                        else
                        {
                            anim.Play("Default", 0, 0.0f);
                            anim.speed = 0.0f;

                            kasa_state = Kasa_State.Attack;
                        }
                    }
                }

                break;

            case Kasa_State.Move:

                if (isOnGround && !isJumping) 
                {
                    MoveToFree();
                }

                IsJump();

                break;

            case Kasa_State.Attack:

                if (isOnGround && !isJumping)
                {
                    MoveToPlayer();
                }

                if(anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.5f) {
                    //anim.speed = 0.0f;
                }

                IsJump();

                break;
        }
        

        Transform_old= transform.position;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            GetPlayerStatus().AddDamage(status.attackPower * Time.fixedDeltaTime * 5);
            playerTransform.GetComponent<PlayerController>().KnokBack(rb.linearVelocity.normalized * 20);

        }
    }

    private void MoveToPlayer()
    {
        Jump(playerTransform.position);

        isJumping = true;
    }

    private void MoveToFree()
    {
        int rand = Random.value < 0.5f ? -1 : 1;
        Jump(transform.position + new Vector3(10.0f, 0.0f, 0.0f)* rand);
        isJumping = true;
    }

    public void Jump(Vector3 Target)
    {
        Vector3 velocity = JumpVelocity(transform.position, Target, JumpHeight);
        Vector3 impulse = velocity * rb.mass; 
        rb.AddForce(impulse, ForceMode.Impulse);
    }

    Vector3 JumpVelocity(Vector3 start, Vector3 end, float height)
    {
        float displacementY = end.y - start.y;
        Vector3 displacementXZ = new Vector3(end.x - start.x, 0, end.z - start.z);

        //上昇時間
        float timeUp = Mathf.Sqrt(-2f * height / Physics.gravity.y);
        //落下時間
        float timeDown = Mathf.Sqrt(2f * (displacementY - height) / FallingGravity);
        float totalTime = timeUp + timeDown;

        Vector3 velocityY = Vector3.up * Mathf.Sqrt(-2f * Physics.gravity.y * height);
        Vector3 velocityXZ = displacementXZ / totalTime;

        return velocityXZ + velocityY;
    }

     private void IsJump()
    {
        if (isJumping)
        {
            if (Transform_old.y <= transform.position.y)//上昇
            {
                Physics.IgnoreLayerCollision(enemyLayer, dashPlatformLayer, true);
                Physics.gravity = new Vector3(0.0f, -9.81f, 0.0f);
            }
            else if (Transform_old.y > transform.position.y)//落下
            {
                if (rb.linearVelocity.y < -2.0f) 
                {
                    Physics.IgnoreLayerCollision(enemyLayer, dashPlatformLayer, false);
                }
                Physics.gravity = new Vector3(0.0f, FallingGravity, 0.0f);

                weakPointEnemy.enabled = true;
                anim.speed = 1.0f;

                if(anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.5f) {
                    anim.speed = 0.0f; //アニメーションの速度を止める
                }


                if (isOnGround)
                {
                    isJumping = false;
                    MoveTime = 0.0f;
                    rb.linearVelocity *= 0.0f;
                    kasa_state = Kasa_State.Stay;

                    anim.speed = 1.0f;
                }
            }

        }
    }
}





