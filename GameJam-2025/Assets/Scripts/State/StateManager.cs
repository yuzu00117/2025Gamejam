using UnityEngine;

public class StateManager
{
    internal StateBase currentState;
    private StateBase nextState;
    private StateBase previousState;

    public StateManager()
    {
        // 初期状態を設定
        currentState = null;
        nextState = null;
        previousState = null;
    }

    public StateManager(StateBase firstState)
    {
        // 初期状態を設定
        currentState = firstState;
    }

    ~StateManager() 
    {
        // ステートの終了処理を呼び出す
        currentState?.Exit();
        currentState = null;
        nextState = null;
    }

    /// <summary>
    /// 更新処理です。呼び出す場合は、スクリプトにあるUpdate関数の一番最後に呼び出してください。
    /// </summary>
    public void Update()
    {
        currentState?.Update();

        // 次のステートが設定されている場合、現在のステートを終了し、新しいステートを開始します
        if (nextState != null) {
            if (currentState != null) {
                Debug.LogFormat("StateManager: ステートを変更します。(現在のステート: {0} -> 次のステート: {1})", currentState.GetType().Name, nextState.GetType().Name);
            }

            currentState?.Exit();
            previousState = currentState;
            currentState = nextState;
            currentState.Enter();
            nextState = null;
        }
    }

    /// <summary>
    /// 物理演算更新処理です。呼び出す場合は、スクリプトにあるFixedUpdate関数の一番最後に呼び出してください。
    /// </summary>
    public void FixedUpdate()
    {
        currentState?.FixedUpdate();
    }

    /// <summary>
    /// トリガーに入ったときに呼ばれるメソッドです。
    /// </summary>
    /// <param name="other">ぶつかったときのコライダー</param>
    public void OnTriggerEnter(Collider other)
        => currentState?.OnTriggerEnter(other);

    /// <summary>
    /// トリガーに入ってるときに呼び出されるメソッドです。
    /// </summary>
    /// <param name="other">ぶつかったときのコライダー</param>
    public void OnTriggerStay(Collider other)
        => currentState?.OnTriggerStay(other);

    /// <summary>
    /// トリガーから出たときに呼ばれるメソッドです。
    /// <paramref name="other"/>ぶつかったときのコライダー</param>
    public void OnTriggerExit(Collider other)
        => currentState?.OnTriggerExit(other);

    /// <summary>
    /// コライダーに衝突したときに呼ばれるメソッドです。
    /// </summary>
    /// <param name="collision">ぶつかったときのコライダー</param>
    public void OnCollisionEnter(Collision collision)
        => currentState?.OnCollisionEnter(collision);

    /// <summary>
    /// コライダーに衝突しているときに呼び出されるメソッドです。
    /// </summary>
    /// <param name="collision">ぶつかったときのコライダー</param>
    public void OnCollisionStay(Collision collision)
        => currentState?.OnCollisionStay(collision);

    /// <summary>
    /// コライダーから出たときに呼ばれるメソッドです。
    /// </summary>
    /// <param name="collision">ぶつかったときのコライダー</param>
    public void OnCollisionExit(Collision collision)
        => currentState?.OnCollisionExit(collision);

    public void UpdateWindow()
        => currentState?.UpdateWindow();

    /// <summary>
    /// ステートを変更します
    /// </summary>
    /// <param name="newState">次に移るステート</param>
    internal void ChangeState(StateBase newState)
    {
#if DEBUG
        if(nextState != null) {
            Debug.LogWarningFormat("StateManager: すでにステートが設定されているため、上書きされてしまいます。(すでに設定されていたステート: {0} )", nextState.GetType().Name);
        }
#endif

        // 次のステートを設定します
        nextState = newState;
    }

    /// <summary>
    /// 現在のステートを取得します
    /// </summary>
    /// <returns>現在のステート</returns>
    public StateBase GetCurrentState()
    {
        return currentState;
    }

    /// <summary>
    /// 次のステートを取得します。
    /// </summary>
    /// <returns>次のステート</returns>
    public StateBase GetNextState()
    {
        return nextState;
    }

    /// <summary>
    /// 前のステートを取得します。
    /// </summary>
    /// <returns>前のステート</returns>
    public StateBase GetPreviousState()
    {
        return previousState;
    }
}
