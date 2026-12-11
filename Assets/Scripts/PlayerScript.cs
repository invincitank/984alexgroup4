using System;
using UnityEngine;
using UnityEngine.SceneManagement;
public class PlayerScript : MonoBehaviour
{
    AudioSource damage;
    AudioSource win;
    public GameObject WinMusic;
    public KeyCode upKey = KeyCode.W;
    public KeyCode downKey = KeyCode.S;
    public KeyCode shootKey = KeyCode.D;
    public float moveSpeed = 6f;
    public float minY = -4.8f;              // calculating values hurts
    public float maxY = 3.6f;
    public int lives = 5;
    public float bulletCooldown;
    public float iFrames;
    float iFramesTimer;
    bool iFrameClear = true;
    float bulletTimer;
    public GameObject bulletPrefab;
    public GameObject chargedBulletPrefab;
    public GameObject Heart1;
    public GameObject Heart2;
    public GameObject Heart3;
    public GameObject Heart4;
    public GameObject Heart5;
    public GameObject Shield;
    public Sprite[] idleFrames;
    public Sprite[] walkFrames;
    public Sprite[] shootFrames;
    public Sprite[] hurtFrames;
    public float animationSpeed = 10f;
    public float shieldDuration;
    public float bulletDuration;
    public float totalCharge = 0f;
    public float totalChargeNeeded = 5f;
    GameObject bullet;
    GameObject chargedBullet;
    SpriteRenderer sr;
    float animTimer;
    float shootTimer;
    float hurtTimer;
    public GameObject shieldTime;
    public GameObject bulletTime;
    public UnityEngine.UI.Image shieldFill;
    public UnityEngine.UI.Image bulletFill;
    public float shieldMax;
    public float bulletMax;
    public GameObject Charged;
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        bulletTimer = bulletCooldown;
        damage = gameObject.GetComponent<AudioSource>();
        win = WinMusic.GetComponent<AudioSource>();
    }
    void Update()
    {
        
        iFramesTimer -= Time.deltaTime;
        if (iFramesTimer <= 0f)
        {
            iFrameClear = true;
        }
        else if (iFramesTimer >0f)
        {
            iFrameClear = false;
        }
        bulletDuration -= Time.deltaTime;
        bulletFill.fillAmount = bulletDuration / bulletMax;
        if(bulletDuration <= 0f)
        {
            bulletCooldown = 0.67f;
            bulletTime.SetActive(false);
        }
        
        shieldDuration -= Time.deltaTime;
        shieldFill.fillAmount = shieldDuration / shieldMax;
        if(shieldDuration <= 0f)
        {
            ShieldDisable();
            shieldTime.SetActive(false);
        }

        if(lives == 5)
        {
            Heart1.SetActive(true);
            Heart2.SetActive(true);
            Heart3.SetActive(true);
            Heart4.SetActive(true);
            Heart5.SetActive(true);
        }
        if(lives == 4)
        {
            Heart1.SetActive(true);
            Heart2.SetActive(true);
            Heart3.SetActive(true);
            Heart4.SetActive(true);
            Heart5.SetActive(false);
        }
        if(lives == 3)
        {
            Heart1.SetActive(true);
            Heart2.SetActive(true);
            Heart3.SetActive(true);
            Heart4.SetActive(false);
            Heart5.SetActive(false);
        }
        else if(lives == 2)
        {
            Heart1.SetActive(true);
            Heart2.SetActive(true);
            Heart3.SetActive(false);
            Heart4.SetActive(false);
            Heart5.SetActive(false);
        }
        else if(lives == 1)
        {
            Heart1.SetActive(true);
            Heart2.SetActive(false);
            Heart3.SetActive(false);
            Heart4.SetActive(false);
            Heart5.SetActive(false);
        }
        else if(lives == 0)
        {
            Heart1.SetActive(false);
            Heart2.SetActive(false);
            Heart3.SetActive(false);
            Heart4.SetActive(false);
            Heart5.SetActive(false);
            Destroy(gameObject);
        }

        bulletTimer -= Time.deltaTime;
        float moveInput = 0;
        if (Input.GetKey(upKey)) { moveInput = 1; }
        if (Input.GetKey(downKey)) { moveInput = -1; }
        float y = transform.position.y + moveInput * moveSpeed * Time.deltaTime;
        y = Mathf.Clamp(y, minY, maxY);
        transform.position = new Vector2(transform.position.x, y);
        if (Input.GetKeyDown(shootKey) && bulletTimer <= 0f)
        {
            bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            shootTimer = shootFrames.Length / animationSpeed;   // shooting animations match the speed (thanks youtube and documentation)
            animTimer = 0; 
            bulletTimer = bulletCooldown;                                 
        }

        if(Input.GetKeyDown(shootKey))
        {
            Destroy(bullet, 1f);
        }
        if(Input.GetKey(shootKey))
        {
            totalCharge += Time.deltaTime;
            if(totalCharge >= totalChargeNeeded)
            {
                Charged.SetActive(true);
            }
        }
        if(Input.GetKeyUp(shootKey))
        {
            AttemptShoot();
            Charged.SetActive(false);
        }
        // animation priority, hurt > everything 
        animTimer += Time.deltaTime;
        shootTimer -= Time.deltaTime;
        hurtTimer -= Time.deltaTime;
        Sprite[] frames = idleFrames;
        if (moveInput != 0) { frames = walkFrames; }
        if (shootTimer > 0) { frames = shootFrames; }
        if (hurtTimer > 0) { frames = hurtFrames; }
        if (frames.Length > 0)
        {
            sr.sprite = frames[(int)(animTimer * animationSpeed) % frames.Length];
        }

    }
    public void HealPlayer()
    {
        ++lives;
    }
    public void IFrames()
    {
        iFramesTimer = iFrames;

    }
    public void AttemptShoot()
    {
        if( totalCharge >= totalChargeNeeded)
        {
            chargedBullet = Instantiate(chargedBulletPrefab, transform.position, Quaternion.identity);
            Destroy(chargedBullet, 5f);
        }
        totalCharge = 0f;
    }
    public void TakeDamage()
    {
        if(iFrameClear == true)
        {
        --lives;
        hurtTimer = hurtFrames.Length / animationSpeed;
        animTimer = 0;
        damage.Play();
        IFrames();
        }
        else if(iFrameClear == false)
        {
            //flash sprite here
        }
    }

    public void ShieldEnable()
    {
        Shield.SetActive(true);
    }
    public void ShieldDisable()
    {
        Shield.SetActive(false);
    }
    public void ShieldDuration()
    {
        shieldDuration = 15f;
        shieldTime.SetActive(true);
    }
    public void BulletDuration()
    {
        bulletDuration = 10f;
        bulletTime.SetActive(true);
    }

    public void OnDestroy()
    {
        if (lives > 0) return;

        if (gameObject.name == "Player1")
        {
            WinText.winner = "Player 2 Wins!";
        }
        else
        {
            WinText.winner = "Player 1 Wins!";
        }
        SceneManager.LoadScene("WinScreen");
        win.Play();
    }
}