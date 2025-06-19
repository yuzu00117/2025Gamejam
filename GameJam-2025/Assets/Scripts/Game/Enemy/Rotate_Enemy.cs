using UnityEngine;
public class Slerp : MonoBehaviour
{//LookRotation
    [Tooltip("対象物")]
    [Header("対象物の設定")]
    [SerializeField] private GameObject target;
    [Header("上下方向の回転")]
    [SerializeField] private bool UpDown;
    [Header("対象物に向く速度")]
    [SerializeField] private float speed;


    private void Update()
    {
        //対象と自分自身の座標からベクトルを計算
        Vector3 vector3 = target.transform.position - this.transform.position;
        //上下方向の回転
        if(!UpDown)
        {
            vector3.y = 0.0f;
        }
        //回転値の算出
        Quaternion quaternion = Quaternion.LookRotation(vector3);
        //算出した回転数をブジェクトのrotateに代入
        this.transform.rotation = Quaternion.Slerp(this.transform.rotation, quaternion, speed);
    }

}