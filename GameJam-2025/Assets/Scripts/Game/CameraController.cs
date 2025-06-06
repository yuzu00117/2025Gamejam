using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float delay = 6.0f;
    [SerializeField] private Vector3 offset = new Vector3(-3, 2, -10);
    [SerializeField] private CameraShake shake;
    [SerializeField] private float shakeDuration = 0.5f;
    [SerializeField] private float shakeMagnitude = 0.5f;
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
