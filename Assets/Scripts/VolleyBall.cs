using System.Numerics;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UIElements;
public class VolleyBall : MonoBehaviour
{
    public PlayerScript leftPlayer;
    public PlayerScript rightPlayer;
    public Transform startLeft;
    public Transform startRight;
    public UnityEngine.Vector2 toP1;
    public UnityEngine.Vector2 toP2;
    private KeyCode hitKey = KeyCode.Space;
    private bool hitChanceP1;
    private bool hitChanceP2;
    public bool bonk;
    public float airTime;
    int playerRoll;
    bool player1Starting = true;
    void Start()
    {
        playerRoll = Random.Range(0,2);
        if(playerRoll == 0)
        {
            player1Starting = true;
        }
        else if(playerRoll == 1)
        {
            player1Starting = false;
        }

        airTime = 8f;
        Launch();
        gameObject.SetActive(true);
    }
    void Update()
    {
        if(Input.GetKeyDown(hitKey) && hitChanceP1 == true)
        {
            transform.DOJump(toP2, 5f, 1, airTime);
        }
        if(Input.GetKeyDown(hitKey) && hitChanceP2 == true)
        {
            transform.DOJump(toP1, 5f, 1, airTime);
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("BallCheckP1"))
        {
            hitChanceP1 = true;
        }
        if (other.CompareTag("BallCheckP2"))
        {
            hitChanceP2 = true;
        }
        if (other.CompareTag("Player"))
        {
            hitChanceP1 = false;
            bonk = true;
        }
        if (other.CompareTag("Player2"))
        {
            hitChanceP2 = false;
            bonk = true;
        }
        if (other.CompareTag("Shield"))
        {
            transform.DOJump(toP2, 4.4f, 1, airTime);
        }
        if (other.CompareTag("Shield2"))
        {
            transform.DOJump(toP1, 4.4f, 1, airTime);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("BallCheckP1"))
        {
            hitChanceP1 = false;
        }
        if (other.CompareTag("BallCheckP2"))
        {
            hitChanceP2 = false;
        }
    }
    void Respawn()
    {
        
    }
    void Launch()
    {
        if(player1Starting == true)
        {
            transform.DOJump(toP1, 4.4f, 1, airTime);
        }
        else if(player1Starting == false)
        {
            transform.DOJump(toP2, 4.4f, 1, airTime);
        }
    }
}