using UnityEngine;

public class NextOrAgain : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "NextScene"; // 次のシーン名を設定
    [SerializeField] private string againSceneName = "AgainScene"; // 再度実行するシーン名を設定
    [SerializeField] private KeyCode nextKey = KeyCode.Space; // 次へ進むキーを設定
    [SerializeField] private KeyCode againKey = KeyCode.R; // 再度実行するキーを設定

    private bool canProccess = true; // 処理可能かどうかのフラグ

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(!canProccess) return; // 処理可能でない場合は何もしない

        // 次へ進むキーが押された場合もしくはAボタンが押された場合
        if (Input.GetKeyDown(nextKey) || Input.GetButtonDown("A")) {
            // 次のシーンへ遷移
            UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneName);
        }

        // 再度実行するキーが押された場合もしくはBボタンが押された場合
        if (Input.GetKeyDown(againKey) || Input.GetButtonDown("B")) {
            // 再度実行するシーンへ遷移
            UnityEngine.SceneManagement.SceneManager.LoadScene(againSceneName);
        }
    }

    public void OnAnimationEvent()
    {
        canProccess = true; // アニメーションイベントが発生したら処理可能にする
    }
}
