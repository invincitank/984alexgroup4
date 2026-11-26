using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;


public class MenuManager : MonoBehaviour
{
    public void OnPlayClick(string sceneName)
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void OnExitClick()
    {
        Application.Quit();
    }
}
