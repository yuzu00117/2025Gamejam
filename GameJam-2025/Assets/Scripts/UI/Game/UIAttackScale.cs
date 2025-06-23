using UnityEngine;

public class UIAttackScale : MonoBehaviour
{
    [SerializeField] private PlayerAttack playerAttack;
    [SerializeField] private Vector3 minScale = new Vector3(0.5f, 2.0f, 1.0f);
    [SerializeField] private Vector3 maxScale = new Vector3(1.0f, 1.0f, 1.0f);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.localScale = minScale;
    }

    // Update is called once per frame
    void Update()
    {
        float per = playerAttack.GetChargePer();

        // スケールの更新
        transform.localScale = Vector3.Lerp(minScale, maxScale, per);
    }
}
