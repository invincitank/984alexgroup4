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

    GameObject bullet;
    void Update()
    {
        float moveInput = 0;

        if (Input.GetKey(upKey)) { moveInput = 1; }
        if (Input.GetKey(downKey)) { moveInput = -1; }

        float y = transform.position.y + moveInput * moveSpeed * Time.deltaTime;
        y = Mathf.Clamp(y, minY, maxY);
        transform.position = new Vector2(transform.position.x, y);

        if (Input.GetKeyDown(shootKey) && bullet == null) 
        {
            bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        }
    }

    public void TakeDamage()
    {
        lives--;

        if (lives <= 0)
        {
            Destroy(gameObject);
        }
    }
}