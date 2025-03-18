using UnityEngine;
using UnityEngine.UI;

public class UIHeart : MonoBehaviour
{
    [SerializeField] private float duration = 0.5f;
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;
    [SerializeField] private Color fullColor = new Color(1.0f, 0.0f, 0.0f);
    [SerializeField] private Color emptyColor = new Color(0.0f, 0.0f, 0.0f);

    private Image image;
    private bool isFull = true;
    private Color nextColor;
    private Color prevColor;
    private bool isChangingColor = false;
    private float time = 0.0f;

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

        if(isChangingColor) {
            fullColor = Color.Lerp(prevColor, nextColor, Easing.EaseOutQuad(time / duration));
            time += Time.deltaTime;

            if (time >= duration) {
                isChangingColor = false;
                time = 0.0f;
                fullColor = nextColor;
            }
        }
    }

    public void SetFull(bool isFull)
    {
        this.isFull = isFull;
    }

    public void SetColor(Color color)
    {
        if(color == fullColor) return;

        isChangingColor = true;
        nextColor = color;
        prevColor = fullColor;
    }
}
