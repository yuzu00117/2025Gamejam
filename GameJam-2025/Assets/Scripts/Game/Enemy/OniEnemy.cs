using UnityEngine;
using UnityEngine.AI;

public class OniEnemy : EnemyBasic
{
    private NavMeshAgent agent;         // NavMeshエージェント
    private Transform player;

    protected override void Start()
    {
        base.Start();

        //agent = GetComponent<NavMeshAgent>();
        player = GamePlayManager.instance.GetPlayer().transform;
    }

    protected override void Move()
    {
        // Z軸の移動を禁止
        transform.position = new Vector3(transform.position.x, transform.position.y, 0.0f);

        //agent.SetDestination(player.position);
    }
}
