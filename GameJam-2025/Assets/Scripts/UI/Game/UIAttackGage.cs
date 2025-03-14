using UnityEngine;

public class UIAttackGage : MonoBehaviour
{
    [SerializeField] private PlayerAttack playerAttack;
    
    private RectTransform rectTransform;
    private Vector3 firstScale;
    private float firstPer = 0.0f;
    private bool isFirst = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        firstScale = transform.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        if (playerAttack.IsAttacking() && isFirst) {
            firstPer = firstScale.x;
            isFirst = false;
        } else if (playerAttack.IsAttacking()) {
            firstScale.x = Mathf.Lerp(firstPer, 0.0f, playerAttack.GetEndVelocity() / playerAttack.GetVelocity().magnitude);
        } else {
            firstScale.x = playerAttack.GetChargePer();
            firstScale.x = Mathf.Clamp(firstScale.x, 0.0f, 1.0f);
            isFirst = true;
        }


        rectTransform.localScale = firstScale;
    }
}
