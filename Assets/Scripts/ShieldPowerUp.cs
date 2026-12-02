using System.Net.NetworkInformation;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class ShieldPowerUp : MonoBehaviour
{
    public float moveSpeed;
    public float health = 3;
    public GameObject Sprite1;
    public GameObject Sprite2;
    public GameObject Sprite3;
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
    public Transform spawnPoint4;
    public Transform spawnPoint5;
    public GameObject PowerUp;
    PowerSpawner PowerSpawner;

    void Start()
    {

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
            RS4,
            RS5,

        };

        int whichPower = UnityEngine.Random.Range( 0, randomSpawn.Length);
        randomSpawn[whichPower]();     

        GetComponent<Rigidbody2D>().linearVelocity = transform.right * moveSpeed;
        
        deleteShield -= Time.deltaTime;
        if(deleteShield <= 0f)
        {
            PowerUp.SetActive(false);
            powerUp.position = spawnPoint.position;
            deleteShield = deleteCountdown;
        }

        if(health == 3)
        {
            Sprite1.SetActive(true);
            Sprite2.SetActive(false);
            Sprite3.SetActive(false);
        }
        else if(health == 2)
        {
            Sprite1.SetActive(false);
            Sprite2.SetActive(true);
            Sprite3.SetActive(false);
        }
        else if(health == 1)
        {
            Sprite1.SetActive(false);
            Sprite2.SetActive(false);
            Sprite3.SetActive(true);
        }
        else if(health == 0)
        {
            Sprite1.SetActive(false);
            Sprite2.SetActive(false);
            Sprite3.SetActive(false);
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
    public void RS4()
    {
        spawnPoint = spawnPoint4;
    }
    public void RS5()
    {
        spawnPoint = spawnPoint5;
    }

}
