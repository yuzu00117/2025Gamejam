using System.Runtime.CompilerServices;
using UnityEngine;

public class AfterImage : MonoBehaviour
{
    [SerializeField] private float maxAfterImageTime = 0.5f;

    private MeshRenderer meshRenderer;
    private float afterImageTime = 0.0f;

    private Color baseColor;
    private float firstAlpha;

    private Color baseEmission;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        baseColor = meshRenderer.material.color;
        baseEmission = meshRenderer.material.GetColor("_EmissionColor");
        firstAlpha = baseColor.a;
    }

    // Update is called once per frame
    void Update()
    {
        // ™X‚É“§–¾‚É‚·‚é
        baseColor.a = Mathf.Lerp(firstAlpha, 0.0f, (afterImageTime / maxAfterImageTime) * (afterImageTime / maxAfterImageTime));
        meshRenderer.material.color = baseColor;

        // ™X‚ÉŒõ‚ç‚¹‚È‚¢
        baseEmission = Color.Lerp(baseEmission, Color.black, (afterImageTime / maxAfterImageTime) * (afterImageTime / maxAfterImageTime));
        meshRenderer.material.SetColor("_EmissionColor", baseEmission);

        afterImageTime += Time.deltaTime;

        // Žc‘œ‚ÌŽžŠÔ‚ªÅ‘åŽžŠÔ‚ð’´‚¦‚½‚çÁ‚·
        if (afterImageTime >= maxAfterImageTime) {
            Destroy(gameObject);
        }
    }
}
