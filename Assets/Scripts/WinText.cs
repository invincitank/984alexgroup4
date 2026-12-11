using UnityEngine;

public class WinText : MonoBehaviour
{
    public static string winner;
    public GameObject player1Text;
    public GameObject player2Text;

    void Start()
    {
        if (winner == "Player 1 Wins!") player1Text.SetActive(true);
        if (winner == "Player 2 Wins!") player2Text.SetActive(true);
    }
}