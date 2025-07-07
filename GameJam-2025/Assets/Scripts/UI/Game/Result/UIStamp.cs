using UnityEngine;
using UnityEngine.UI;

public class UIStamp : MonoBehaviour
{
    [SerializeField] private Sprite clearImage;
    [SerializeField] private Sprite failImage;

    private Image image;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        image = GetComponent<Image>();
        image.sprite = !GameManager.instance.isGameOver ? clearImage : failImage;
    }

    // Update is called once per frame
    void Update()
    {
    }
}
