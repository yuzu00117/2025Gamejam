using UnityEngine;
using UnityEditor;

/// <summary>
/// WeakPointEnemy の Editor 拡張：角度指定をダイヤル風 UI で可視化
/// </summary>
[CustomEditor(typeof(WeakPointEnemy))]
public class WeakPointEnemyEditor : Editor
{
    private const float DialRadius = 50f;

    public override void OnInspectorGUI()
    {
        // 対象を取得
        WeakPointEnemy enemy = (WeakPointEnemy)target;

        // 通常のInspectorを表示
        DrawDefaultInspector();

        // ランダム分割でないときのみ角度UIを表示
        if (!enemy.isRandomDivide)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Angle Visualizer", EditorStyles.boldLabel);

            // 円形UIを描画
            Rect rect = GUILayoutUtility.GetRect(DialRadius * 2, DialRadius * 2);
            Vector2 center = rect.center;

            Handles.BeginGUI();
            Handles.color = Color.gray;
            Handles.DrawWireDisc(center, Vector3.forward, DialRadius);

            // 現在の角度の線
            float rad = enemy.angle * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rad), -Mathf.Sin(rad)); // Y反転に注意
            Vector2 end = center + dir * DialRadius;

            Handles.color = Color.red;
            Handles.DrawLine(center, end);
            Handles.EndGUI();

            // 数値入力でも調整可能
            EditorGUILayout.Space();
            enemy.angle = EditorGUILayout.Slider("Angle", enemy.angle, 0, 360);

            // 角度を45度単位に制限
            enemy.angle = Mathf.Round(enemy.angle / 45f) * 45f;
        }

        if (GUI.changed)
        {
            EditorUtility.SetDirty(enemy);
        }
    }
}
