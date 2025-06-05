using UnityEngine;
using UnityEngine.AI;

public class OniStateBase : StateBase
{
    protected OniEnemy oni;
    protected Rigidbody rb;
    protected Transform player;
    protected NavMeshAgent agent;

    /// <summary>
    /// コンストラクタです。
    /// </summary>
    /// <param name="oni">鬼</param>
    public OniStateBase(OniEnemy oni, StateManager manager) : base(manager, oni.transform)
    {
        this.oni = oni;
    }

    /// <summary>
    /// コンストラクタです。
    /// </summary>
    protected OniStateBase() : base() { }

    protected override void Awake()
    {
        base.Awake();

        rb = oni.GetComponent<Rigidbody>();
        agent = oni.GetComponent<NavMeshAgent>();
        player = GamePlayManager.instance.GetPlayer();
    }

    protected override void Exit()
    {
        base.Exit();

        OniStateBase nextState = (OniStateBase)GetNextState();

        Debug.Log("Exit: " + nextState.GetType().Name);
        //oni.currentStateName = nextState.GetType().Name;

        nextState.oni = oni;
        nextState.rb = rb;
        nextState.player = player;
        nextState.agent = agent;
    }
}
