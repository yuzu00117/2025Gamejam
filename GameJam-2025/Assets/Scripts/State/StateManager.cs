using UnityEngine;

public class StateManager
{
    private StateBase currentState;
    private StateBase nextState;

    public StateManager(StateBase firstState)
    {
        // 初期状態を設定
        nextState = firstState;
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
            currentState?.Exit();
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
    /// ステートを変更します
    /// </summary>
    /// <param name="newState">次に移るステート</param>
    public void ChangeState(StateBase newState)
    {
#if DEBUG
        if(nextState != null) {
            Debug.LogWarningFormat("StateManager: すでにステートが設定されているため、上書きされてしまいます。(すでに設定されていたステート: {0} )", nextState.GetType().Name);
        }
#endif

        // 次のステートを設定します
        nextState = newState;
    }
}
