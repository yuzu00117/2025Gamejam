using UnityEngine;

public class UIComboActive : MonoBehaviour
{
    private bool isPrevComboActive = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // 前フレームと今のコンボの状態が変化していたときに処理する
        if(GamePlayManager.instance.IsComboActive() != isPrevComboActive) {
            isPrevComboActive = GamePlayManager.instance.IsComboActive();

            // 子オブジェクトのアクティブ状態を切り替える
            foreach (Transform child in transform) {
                child.gameObject.SetActive(isPrevComboActive);
            }
        }
    }
}
