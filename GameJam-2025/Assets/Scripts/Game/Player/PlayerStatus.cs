using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStatus : MonoBehaviour
{
    [SerializeField] private Transform heartUIParent;
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private UIShake shake;
    [SerializeField] private float uiDuration = 0.5f;
    [SerializeField] private float uiMagnitude = 0.1f;
    [SerializeField] private float uiVibration = 0.1f;
    [SerializeField] private float uiPopTime = 0.5f;

    private UIPop pop;

    private int health = 3;
    private UIHeart[] hearts;
    private float damageTime = 0.0f;
    private float healTime = 0.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = maxHealth;
        hearts = new UIHeart[maxHealth];

        // ÉnÅ[ÉgÇÃêîÇæÇØUIHeartÇê∂ê¨
        for (int i = 0; i < maxHealth; i++) {
            hearts[i] = heartUIParent.GetChild(i).GetComponent<UIHeart>();
        }

        pop = heartUIParent.GetComponent<UIPop>();
    }

    // Update is called once per frame
    void Update()
    {
        damageTime += Time.deltaTime;
        healTime += Time.deltaTime;

        if (damageTime > 5.0f) {
            AddDamage(2);
            damageTime = 0.0f;
        }

        if (healTime > 2.0f) {
            AddHealth(1);
            healTime = 0.0f;
        }
    }

    public void AddDamage(int damage)
    {
        health -= damage;

        if (health < 0) {
            health = 0;
        }

        for (int i = 0; i < health; i++) {
            hearts[i].SetFull(true);
        }

        for (int i = health; i < maxHealth; i++) {
            hearts[i].SetFull(false);
        }

        shake.StartShake(uiDuration, uiMagnitude, uiVibration);
    }

    public void AddHealth(int health)
    {
        this.health += health;

        if (this.health > maxHealth) {
            this.health = maxHealth;
        }

        for (int i = 0; i < this.health; i++) {
            hearts[i].SetFull(true);
        }

        for (int i = this.health; i < maxHealth; i++) {
            hearts[i].SetFull(false);
        }

        pop.StartPop(uiPopTime);
    }
}
