using System;
using UnityEditorInternal;
using UnityEngine;

public class StateBase
{
    public Transform transform {get; private set; }
    internal StateManager stateManager = null;

    /// <summary>
    /// コンストラクタです。
    /// </summary>
    public StateBase() { }

    /// <summary>
    /// コンストラクタです。
    /// </summary>
    /// <param name="stateManager">ステートのマネージャーです</param>
    /// <param name="transform">Transform</param>
    public StateBase(StateManager stateManager, Transform transform)
    {
        this.stateManager = stateManager;
        stateManager.currentState = this;
        this.transform = transform;
    }

    /// <summary>
    /// ステートが開始されたときに呼ばれるメソッドです。
    /// </summary>
    protected internal virtual void Enter() { }

    /// <summary>
    /// ステートの更新処理を行うメソッドです。
    /// </summary>
    protected internal virtual void Update() { }

    /// <summary>
    /// ステートの物理演算更新処理を行うメソッドです。
    /// </summary>
    protected internal virtual void FixedUpdate() { }

    /// <summary>
    /// トリガーに入ったときに呼ばれるメソッドです。
    /// </summary>
    /// <param name="other">ぶつかったときのコライダー</param>
    protected internal virtual void OnTriggerEnter(Collider other) { }

    /// <summary>
    /// トリガーに入ってるときに呼び出されるメソッドです。
    /// </summary>
    /// <param name="other">ぶつかったときのコライダー</param>
    protected internal virtual void OnTriggerStay(Collider other) { }

    /// <summary>
    /// トリガーから出たときに呼ばれるメソッドです。
    /// <paramref name="other"/>ぶつかったときのコライダー</param>
    protected internal virtual void OnTriggerExit(Collider other) { }

    /// <summary>
    /// コライダーに衝突したときに呼ばれるメソッドです。
    /// </summary>
    /// <param name="collision">ぶつかったときのコライダー</param>
    protected internal virtual void OnCollisionEnter(Collision collision) { }

    /// <summary>
    /// コライダーに衝突しているときに呼び出されるメソッドです。
    /// </summary>
    /// <param name="collision">ぶつかったときのコライダー</param>
    protected internal virtual void OnCollisionStay(Collision collision) { }

    /// <summary>
    /// コライダーから出たときに呼ばれるメソッドです。
    /// </summary>
    /// <param name="collision">ぶつかったときのコライダー</param>
    protected internal virtual void OnCollisionExit(Collision collision) { }

    protected internal virtual void UpdateWindow() { }

    /// <summary>
    /// ステートが終了する際に呼ばれるメソッドです。
    /// </summary>
    protected internal virtual void Exit()
    {
        var nextState = GetNextState();
        if (nextState != null) {
            nextState.transform = transform;
        }
    }

    /// <summary>
    /// ステートの初期化が終わった後に呼ばれるメソッドです。
    /// </summary>
    protected virtual void Awake() { }

    /// <summary>
    /// ステートマネージャを取得します
    /// </summary>
    /// <returns>ステートマネージャ</returns>
    public StateManager GetStateManager()
    {
        return stateManager;
    }

    /// <summary>
    /// ステートを変更します
    /// </summary>
    /// <param name="stateBase">次のステート</param>
    public void ChangeState(StateBase stateBase)
    {
        if(stateManager == null) {
            stateManager = new StateManager(this);
        }

        stateBase.stateManager = stateManager;
        Awake();

        stateManager.ChangeState(stateBase);
    }

    /// <summary>
    /// 現在のステートを取得します
    /// </summary>
    /// <returns>現在のステート</returns>
    public StateBase GetCurrentState()
    {
        return stateManager.GetCurrentState();
    }


    /// <summary>
    /// 前のステートを取得します
    /// </summary>
    /// <returns>前のステート</returns>
    public StateBase GetPreviousState()
    {
        return stateManager.GetPreviousState();
    }

    /// <summary>
    /// 次のステートを取得します。
    /// </summary>
    /// <returns>次のステート</returns>
    public StateBase GetNextState()
    {
        return stateManager.GetNextState();
    }
}
