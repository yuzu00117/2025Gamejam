using UnityEngine;
using UnityEngine.UI;

public class UIEvaluationResult : MonoBehaviour
{
    [SerializeField] private Sprite ryo;
    [SerializeField] private Sprite sai;
    [SerializeField] private int criterion = 500;
    [SerializeField] private ScoreInfo scoreInfo;

    private Image image;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        image = GetComponent<Image>();
        
        if(scoreInfo.GetCount() >= criterion) {
            image.sprite = sai;
        } else {
            image.sprite = ryo;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
