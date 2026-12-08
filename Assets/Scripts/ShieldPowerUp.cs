using System.Net.NetworkInformation;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class ShieldPowerUp : MonoBehaviour
{
    public float moveSpeed;
    public float health = 2;
    public Sprite Sprite1;
    public Sprite Sprite2;
    float deleteCountdown = 8f;
    float deleteTimer;
    float deleteShield;
    public PlayerScript player1Script;
    public PlayerScript player2Script;
    public Transform powerUp;
    public Transform spawnPoint;
    public Transform spawnPoint1;
    public Transform spawnPoint2;
    public Transform spawnPoint3;
    public GameObject PowerUp;
    PowerSpawner PowerSpawner;
    SpriteRenderer sr;

    void Start()
    {
        sr = gameObject.GetComponent<SpriteRenderer>();
    }

    public void DeleteShield()
    {
        deleteTimer = deleteCountdown;
    }

    // Update is called once per frame
    void Update()
    {
        System.Action[] randomSpawn = new System.Action[]
        {
            RS1,
            RS2,
            RS3,
        };

        int whichPower = UnityEngine.Random.Range( 0, randomSpawn.Length);
        randomSpawn[whichPower]();     

        GetComponent<Rigidbody2D>().linearVelocity = Vector2.down * moveSpeed;
        
        deleteShield -= Time.deltaTime;
        if(deleteShield <= 0f)
        {
            PowerUp.SetActive(false);
            powerUp.position = spawnPoint.position;
            deleteShield = deleteCountdown;
        }

        if(health == 2)
        {
            sr.sprite = Sprite1;
        }
        else if(health == 1)
        {
            sr.sprite = Sprite2;
        }
        else if(health == 0)
        {
            sr.sprite = null;
        }
    }
    public void P1TakeDamage()
    {
        health--;
        if (health <= 0)
        {
            player1Script.ShieldEnable();
            player1Script.ShieldDuration();
            PowerUp.SetActive(false);
            powerUp.position = spawnPoint.position;
            health = 3;
        }
    }
    public void P2TakeDamage()
    {
        health--;
        if (health <= 0)
        {
            player2Script.ShieldEnable();
            player2Script.ShieldDuration();
            PowerUp.SetActive(false);
            powerUp.position = spawnPoint.position;
            health = 3;
        }
    }
    public void RS1()
    {
        spawnPoint = spawnPoint1;
    }
    public void RS2()
    {
        spawnPoint = spawnPoint2;
    }
    public void RS3()
    {
        spawnPoint = spawnPoint3;
    }
}
