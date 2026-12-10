using JetBrains.Annotations;
using UnityEngine;
using System;
using System.Linq;
using System.Collections.Generic;

public class PowerSpawner : MonoBehaviour
{
    public int numberOfPowers = 3;
    public Vector2 spawnPoint = new Vector2(0, 20);
    public GameObject BulletPower;
    public GameObject ShieldPower;
    public GameObject HealPower;
    public float powerTimer = 15f;
    public float minRespawnTime;
    public float maxRespawnTime;
    public BulletPowerUp BulletPowerUp;
    public ShieldPowerUp ShieldPowerUp;
    public HealPowerUp HealPowerUp;


    void Start()
    {
        PowerTimer();
    }
    void Update()
    {
        powerTimer -= Time.deltaTime;

        if(powerTimer <=0)
        {
            PowerRespawn();
            PowerTimer();
        }
    }
    void BulletSpeed()
    {
        {
            BulletPower.SetActive(true);
            BulletPowerUp.DeleteBullet();
        }
    }

    void Shield()
    {
        {
            ShieldPower.SetActive(true);
            ShieldPowerUp.DeleteShield();
        }
    }

    void HealthPower()
    {
        {
            HealPower.SetActive(true);
            HealPowerUp.DeleteHeal();
        }
    }

    public void PowerRespawn()
    {
        System.Action[] allPowers = new System.Action[]
        {
            BulletSpeed,
            Shield,
            HealthPower,

        };

        int whichPower = UnityEngine.Random.Range( 0, allPowers.Length);
        allPowers[whichPower]();
    }

    public void PowerTimer()
    {
        powerTimer = UnityEngine.Random.Range(minRespawnTime, maxRespawnTime);
    }
}



