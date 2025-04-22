using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStatus", menuName = "Scriptable Game/EnemyStatus")]
public class EnemyStatus : ScriptableObject
{
    public string enemyName;             // “G‚Ì–¼‘O
    public float maxHealth = 20.0f;         // Å‘åHP
    public float attackPower = 5.0f;       // UŒ‚—Í
    public float attackSpeed = 3.0f;       // UŒ‚‘¬“x
    public float moveSpeed = 3.0f;         // ˆÚ“®‘¬“x
    public float attackRange = 3.0f;       // UŒ‚”ÍˆÍ
    public float attackInterval = 1.5f;    // UŒ‚ŠÔŠu
    public float attackKnockback = 3.0f;            // UŒ‚ƒmƒbƒNƒoƒbƒN
    public float attackKnockbackTime = 3.0f;       // UŒ‚ƒmƒbƒNƒoƒbƒNŠÔ
    public float score = 10.0f;            // ƒXƒRƒA
    public float healPlayer = 3.0f;
}
