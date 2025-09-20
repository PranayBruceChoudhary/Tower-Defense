using UnityEngine;
using UnityEngine.Audio;
using System;
public class Enemy : MonoBehaviour {
    public float speed = 10;
    public string name;
    public int LivesValue = 1;
    public int value = 10;
    public float health = 100;
    public float startSpeed = 10f;
    public AudioSource audioSource;


    void Start()
    {
        speed = startSpeed;
    }

    public void takeDamage (float amount)
    {
        health -= amount;
        if(health <= 0)
        {
            Die();
            PlayerStats.killcount++;
            if(String.Equals(name,"Scout"))
            {
                PlayerStats.ScoutKillCount++;
            }
            if (String.Equals(name, "MiniBoss"))
            {
                PlayerStats.MiniBossKillCount++;
            }
            if (String.Equals(name, "Boss"))
            {
                PlayerStats.BossKillCount++;
            }
            if (String.Equals(name, "Tank"))
            {
                PlayerStats.TankKillCount++;
            }
            if (String.Equals(name, "Enemy"))
            {
                PlayerStats.EnemyKillCount++;
            }
        }
    }
    
    public void Slow(float pct)
    {
        speed = startSpeed * (1f - pct);
    }
    void Die()
    {

        Destroy(gameObject);
        System.Random numberGenerator = new System.Random();
        if (numberGenerator.Next(1, 3) == 1)
        {
            FindObjectOfType<audioManager>().Play("EnemyDeath");
        }
        PlayerStats.money += value;
    }

   

}
