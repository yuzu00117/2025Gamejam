using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float delay = 6.0f;
    [SerializeField] private Vector3 offset = new Vector3(-3, 2, -10);
    [Space(20)]
    [Header("シェイクの設定")]
    [SerializeField] private CameraShake shake;
    [Tooltip("カメラシェイクが持続するまでの時間を設定してください。(0.5と設定したら0.5秒間シェイクされます。)")]
    [SerializeField] private float shakeDuration = 0.5f;
    [Tooltip("カメラシェイクの長さを設定してください。(0.5と設定したら0.5の長さでシェイクします)")]
    [SerializeField] private float shakeMagnitude = 0.5f;
    [Tooltip("カメラシェイクの振動数を設定してください。(10と設定したら10回振動します)")]
    [SerializeField] private float shakeVibration = 10.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = new Vector3(player.position.x, player.position.y, 0.0f) + offset;
        GamePlayManager.instance.OnAddCombo += OnAddCombo; // コンボ追加イベントを登録
    }

    void OnDestroy()
    {
        GamePlayManager.instance.OnAddCombo -= OnAddCombo; // コンボ追加イベントを解除
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 pos = new Vector3(player.position.x, player.position.y, 0.0f) + offset + shake.transform.localPosition;
        transform.position = Vector3.Lerp(transform.position, pos, delay * Time.deltaTime);
    }

    private void OnAddCombo()
    {
        shake.StartShake(shakeDuration, shakeMagnitude, shakeVibration);
    }
}
