
//using UnityEngine;
//using CriWare; // CRIWARE名前空間

//public class Landing_SE : MonoBehaviour
//{
//    public string cueSheetName = "Cue_footsteps"; // 自分のCueSheet名
//    public string SECueName = "footsteps";  // 自分ののSE名

  
//    AttackSE();
      

//    void AttackSE()
//    {
//        // 攻撃処理（ここにアニメーション再生などを入れる）
//        Debug.Log("Landing sound!");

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