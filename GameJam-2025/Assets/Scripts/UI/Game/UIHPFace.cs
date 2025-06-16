using UnityEngine;
using UnityEngine.UI;

public class UIHPFace : MonoBehaviour
{
    private PlayerStatus playerStatus;
    private Material material;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerStatus = GamePlayManager.instance.GetPlayer().GetComponent<PlayerStatus>();
        var image = gameObject.GetComponent<Image>();
        material = image.material;
    }

    // Update is called once per frame
    void Update()
    {
        float healthPer = 1.0f - playerStatus.GetHealth() / playerStatus.maxHealth;
        material.SetFloat("_Per", healthPer);
    }
}
