using System;
using UnityEngine;
public class Player : MonoBehaviour
{
    public KeyCode upKey = KeyCode.W;
    public KeyCode downKey = KeyCode.S;
    public KeyCode shootKey = KeyCode.D;
    public float moveSpeed = 6f;
    public float minY = -4.8f;              // calculating values hurts
    public float maxY = 3.6f;
    public int lives = 3;
    public GameObject bulletPrefab;
    public GameObject Heart1;
    public GameObject Heart2;
    public GameObject Heart3;
    public Sprite[] idleFrames;
    public Sprite[] walkFrames;
    public Sprite[] shootFrames;
    public Sprite[] hurtFrames;
    public float animationSpeed = 10f;
    GameObject bullet;
    SpriteRenderer sr;
    float animTimer;
    float shootTimer;
    float hurtTimer;
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        if(lives == 3)
        {
            gameObject.SetActive(Heart1);
            gameObject.SetActive(Heart2);
            gameObject.SetActive(Heart3);
        }
        if(lives == 2)
        {
            gameObject.SetActive(Heart1);
            gameObject.SetActive(Heart2);
        }
        if(lives == 1)
        {
            gameObject.SetActive(Heart1);
        }
        if(lives == 0)
        {
            Destroy(gameObject);
        }
        float moveInput = 0;
        if (Input.GetKey(upKey)) { moveInput = 1; }
        if (Input.GetKey(downKey)) { moveInput = -1; }
        float y = transform.position.y + moveInput * moveSpeed * Time.deltaTime;
        y = Mathf.Clamp(y, minY, maxY);
        transform.position = new Vector2(transform.position.x, y);
        if (Input.GetKeyDown(shootKey) && bullet == null)
        {
            bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            shootTimer = shootFrames.Length / animationSpeed;   // shooting animations match the speed (thanks youtube and documentation)
            animTimer = 0;                                     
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
    public void TakeDamage()
    {
        lives--;
        if(lives >= 2)
        hurtTimer = hurtFrames.Length / animationSpeed;
        animTimer = 0;
    }
}