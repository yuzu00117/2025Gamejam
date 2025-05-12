using UnityEngine;

public class StateBase
{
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
    /// ステートが終了する際に呼ばれるメソッドです。
    /// </summary>
    protected internal virtual void Exit() { }
}
