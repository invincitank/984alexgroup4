using System.Net.NetworkInformation;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class HealPowerUp : MonoBehaviour
{
    public float moveSpeed;
    public float health = 2;
    public Sprite Sprite1;
    public Sprite Sprite2;
    float deleteCountdown = 8f;
    float deleteHealth;
    public PlayerScript player1Script;
    public PlayerScript player2Script;
    public Transform powerUp;
    public Transform spawnPoint;
    public Transform spawnPoint1;
    public GameObject PowerUp;
    PowerSpawner PowerSpawner;
    SpriteRenderer sr;

    void Start()
    {
        sr = gameObject.GetComponent<SpriteRenderer>();
    }
    
    public void DeleteHeal()
    {
        deleteHealth = deleteCountdown;
    }

    // Update is called once per frame
    void Update()
    {
        System.Action[] randomSpawn = new System.Action[]
        {
            RS1
        };

        int whichPower = UnityEngine.Random.Range( 0, randomSpawn.Length);
        randomSpawn[whichPower]();

        GetComponent<Rigidbody2D>().linearVelocity = Vector2.down * moveSpeed;
        
        deleteHealth -= Time.deltaTime;
        if(deleteHealth <= 0f)
        {
            PowerUp.SetActive(false);
            powerUp.position = spawnPoint.position;
            deleteHealth = 0f;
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
            player1Script.bulletCooldown = 0f;
            player1Script.HealPlayer();
            player1Script.HealPlayer();
            PowerUp.SetActive(false);
            powerUp.position = spawnPoint.position;
            health = 2;
            
        }
    }
    public void P2TakeDamage()
    {
        health--;
        if (health <= 0)
        {
            player2Script.bulletCooldown = 0f;
            player2Script.HealPlayer();
            player2Script.HealPlayer();
            PowerUp.SetActive(false);
            powerUp.position = spawnPoint.position;
            health = 2;
        }
    }
    public void RS1()
    {
        spawnPoint = spawnPoint1;
    }
}
