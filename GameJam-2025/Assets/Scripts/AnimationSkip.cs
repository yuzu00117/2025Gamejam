using UnityEngine;

public class AnimationSkip : MonoBehaviour
{
    [SerializeField] private KeyCode skipKey = KeyCode.Space; // スキップキーを設定
    private Animator animator; // Animatorコンポーネントを格納する変数


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        // スキップキーもしくはコントローラーのAボタンが押された場合
        if (Input.GetKeyDown(skipKey) || Input.GetButtonDown("A")) {
            // フレームをスキップする
            if (animator != null) {
                animator.speed = 1000f; // アニメーションの速度を非常に速く設定
            } else {
                Debug.LogError("Animator component is not assigned.");
            }
        }

    }
}
