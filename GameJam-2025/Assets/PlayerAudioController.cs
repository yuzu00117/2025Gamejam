using UnityEngine;
using CriWare;

public class PlayerAudioController : MonoBehaviour
{
    public string cueSheetName = "Cue_footsteps";  // 自分のCueSheet名
    public string SECueName = "footsteps";         // 再生したいSE名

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
            wasOnGround = controller.IsOnGround(); // ここでも null チェック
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
                atomSource.cueSheet = cueSheetName;
                atomSource.Play(SECueName);
            }
            else
            {
                Debug.LogWarning("CriAtomSourceがアタッチされていません。");
            }
        }

        if (isOnGround && isMoving)
        {
            // 一定間隔で足音を鳴らす
            if (Time.time - lastStep >= stepInterval)
            {
                lastStep = Time.time;  // 最後に足音を鳴らした時間を更新
                atomSource.cueSheet = cueSheetName;
                atomSource.Play(SECueName);  // 歩行中の足音
            }
        }

        wasOnGround = isOnGround;
    }

   
}
