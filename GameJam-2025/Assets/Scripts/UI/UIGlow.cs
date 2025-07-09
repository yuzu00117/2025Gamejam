using UnityEngine;
using UnityEngine.UI;

public class UIGlow : MonoBehaviour
{
    private Color glowColor = new Color(1.2f, 1.2f, 0.5f, 1f);
    [SerializeField] private float glowSpeed = 1f;
    private Image image;
    private Color originalColor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        image = GetComponent<Image>();
        originalColor = image.color;
    }

    // Update is called once per frame
    void Update()
    {
        float glowIntensity = Mathf.PingPong(Time.time * glowSpeed, 1f);
        image.color = Color.Lerp(originalColor, glowColor, glowIntensity);
    }
}
