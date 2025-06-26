using UnityEngine;
using CriWare;

public class PlayerAudioController : MonoBehaviour
{

    public string cueSheetName = "asioto2";  // 自分のCueSheet名
    public string SECueName = "asioto2";         // 再生したいSE名

    public string cueSheetNameTyaku = "Tyaku";  // 自分のCueSheet名
    public string TyakuCueName = "ジャンプの着地";         // 再生したいSE名

    private PlayerController controller;
    private CriAtomSource atomSource;
    private bool wasOnGround;

    private float stepInterval = 0.5f;
    private float lastStep = 0f;

    void Start()
    {
        controller = GetComponent<PlayerController>();
        atomSource = GetComponent<CriAtomSource>();

        if (controller == null)
        {
            Debug.LogError("PlayerController がアタッチされていません。");
        }

        

        if (controller != null)
        {
            wasOnGround = controller.IsOnGround();
            Debug.Log("入った！");
        }

        
    }

    void Update()
    {

        if (controller == null || atomSource == null) return;

        bool isOnGround = controller.IsOnGround();

        bool isMoving = controller.GetMove().x != 0.0f;  // 横方向の移動があれば足音を鳴らす

        // 着地の瞬間を検出
        if (!wasOnGround && isOnGround)
        {
            Debug.Log("着地した！");
            Debug.Log("Landing sound!");

            // 攻撃音をCRI Atomで再生
           
            if (atomSource != null)
            {
                atomSource.cueSheet = cueSheetNameTyaku;
                atomSource.Play(TyakuCueName);
            }
            else
            {
                Debug.LogWarning("CriAtomSourceがアタッチされていません。");
            }
        }

        if (isOnGround && isMoving)
        {
            Debug.Log("動く！");
            // 一定間隔で足音を鳴らす
            if (Time.time - lastStep >= stepInterval)
            {
                lastStep = Time.time;  // 最後に足音を鳴らした時間を更新
                atomSource.cueSheet = cueSheetName;
                atomSource.Play(SECueName);  // 歩行中の足音
                Debug.Log("歩いた！");
            }
        }

        wasOnGround = isOnGround;
    }

   
}
