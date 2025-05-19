
//using UnityEngine;
//using CriWare; // CRIWARE名前空間

//public class AttackSE : MonoBehaviour
//{
//    public string cueSheetName = "CueSheet_1"; // 自分のCueSheet名
//    public string attackCueName = "ken";  // 攻撃時のSE名

//    void Update()
//    {
//        if (Input.GetMouseButtonDown(0)) // 左クリック
//        {
//            AttackSE();
//        }
//    }

//    void AttackSE()
//    {
//        // 攻撃処理（ここにアニメーション再生などを入れる）
//        Debug.Log("Player Attack!");

//        // 攻撃音をCRI Atomで再生
//        CriAtomSource atomSource = GetComponent<CriAtomSource>();
//        if (atomSource != null)
//        {
//            atomSource.cueSheet = cueSheetName;
//            atomSource.Play(attackCueName);
//        }
//        else
//        {
//            Debug.LogWarning("CriAtomSourceがアタッチされていません。");
//        }
//    }
//}