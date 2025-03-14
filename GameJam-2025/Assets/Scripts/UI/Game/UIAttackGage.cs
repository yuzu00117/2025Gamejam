using UnityEngine;

public class UIAttackGage : MonoBehaviour
{
    [SerializeField] private PlayerAttack playerAttack;
    
    private RectTransform rectTransform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {
        //float per = 1.0f - playerAttack.GetAttackTime() / playerAttack.maxCoolTime;

        //rectTransform.localScale = new Vector3(1.0f, per, 1.0f);
    }
}
