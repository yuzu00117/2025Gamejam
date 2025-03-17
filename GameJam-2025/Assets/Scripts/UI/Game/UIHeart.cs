using UnityEngine;
using UnityEngine.UI;

public class UIHeart : MonoBehaviour
{
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;
    [SerializeField] private Color fullColor = new Color(1.0f, 0.0f, 0.0f);
    [SerializeField] private Color emptyColor = new Color(0.0f, 0.0f, 0.0f);

    private Image image;
    private bool isFull = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        image = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        if(isFull) {
            image.sprite = fullHeart;
            image.color = fullColor;
        } else {
            image.sprite = emptyHeart;
            image.color = emptyColor;
        }
    }

    public void SetFull(bool isFull)
    {
        this.isFull = isFull;
    }
}
