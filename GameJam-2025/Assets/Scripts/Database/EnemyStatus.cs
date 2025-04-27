using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStatus", menuName = "Scriptable Game/EnemyStatus")]
public class EnemyStatus : ScriptableObject
{
    public string enemyName;             // 敵の名前
    public float maxHealth = 20.0f;         // 最大HP
    public float attackPower = 5.0f;       // 攻撃力
    public float attackSpeed = 3.0f;       // 攻撃速度
    public float moveSpeed = 3.0f;         // 移動速度
    public float attackRange = 3.0f;       // 攻撃範囲
    public float attackInterval = 1.5f;    // 攻撃間隔
    public float attackKnockback = 3.0f;            // 攻撃ノックバック
    public float attackKnockbackTime = 3.0f;       // 攻撃ノックバック時間
    public float score = 10.0f;            // スコア
    public float healPlayer = 3.0f;
    public Material lineMaterial; // ラインマテリアル
}
