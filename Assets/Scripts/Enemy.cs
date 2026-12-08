using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int health = 1;                  // all these values are on the prefabs if they need changing
    public float speed = 1.5f;
    public float shootMin = 10f;
    public float shootMax = 25f;
    public GameObject bulletPrefab;
    public Sprite[] walkingFrames;
    float animTimer;
    public float animationSpeed = 2f;
    float distance;
    bool onRight;
    float shootTimer;
    float healthRoll;
    PlayerScript player;
    public SpriteRenderer sr;   
    public GameObject HealthOutline; 
    public bool healthEnemy = false;                    
    public void Setup(float startDistance, bool right, PlayerScript myPlayer)
    {
        distance = startDistance;
        onRight = right;
        player = myPlayer;
        sr = GetComponent<SpriteRenderer>();
        shootTimer = Random.Range(shootMin, shootMax);
        healthRoll = Random.Range(1,100);
        if(healthRoll >= 95)
        {
            healthEnemy = true;
        }
        if(healthEnemy == true)
        {
            HealthOutline.SetActive(true);
        } 

        MoveAlongPath();
    }
    void Update()
    {
        distance += speed * Time.deltaTime;
        if (distance > 56.4f)
        {
            if (player != null) { player.TakeDamage(); }   
            Destroy(gameObject);
            return;
        }
        MoveAlongPath();
        shootTimer -= Time.deltaTime;
        if (shootTimer <= 0)
        {
            Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            shootTimer = Random.Range(shootMin, shootMax);
        }

        animTimer += Time.deltaTime;
        Sprite[] frames = walkingFrames;
        if (frames.Length > 0)
        {
            sr.sprite = frames[(int)(animTimer * animationSpeed) % frames.Length];
        }
    }
    public void TakeDamage()
    {
        health--;
        if (health <= 0 && healthEnemy == false)
        {
            Destroy(gameObject);
        }
        else if (health <= 0 && healthEnemy == true)
        {
            Destroy(gameObject);
            player.HealPlayer();
        }
    }
    void MoveAlongPath()
    {
        int lane = (int)(distance / 9.6f);
        float along = distance - lane * 9.6f;
        float x = -0.6f - 1.2f * lane;
        float y;
        bool goingDown = (lane % 2 == 0);
        if (along <= 8.4f)
        {
            if (goingDown) { y = 3.6f - along; } // more value calculations for enemy pathing :D
            else { y = -4.8f + along; }
        }
        else
        {
            x = x - (along - 8.4f);
            if (goingDown) { y = -4.8f; }
            else { y = 3.6f; }
        }
        if (onRight) { x = -x; }
        transform.position = new Vector3(x, y, 0);
    }
}