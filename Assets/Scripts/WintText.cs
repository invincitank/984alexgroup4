using UnityEngine;
using UnityEngine.UI;

public class WintText : MonoBehaviour

{
    public GameObject Player1;
    public GameObject Player2;
    public Text winText;
    PlayerScript PlayerScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(Player1 == null)
        {
            winText.text = "Player 2 Wins!";
        }
        if(Player2 == null)
        {
            winText.text = "Player 1 Wins!";
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
