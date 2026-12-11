using UnityEngine;
using UnityEngine.Rendering;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection.Emit;
using Unity.VectorGraphics;
using UnityEngine.SceneManagement;

public class StartScript : MonoBehaviour
{
    SpriteRenderer sr;
    SpriteRenderer sr2;
    public KeyCode shootKey = KeyCode.D;
    public KeyCode shootKey2 = KeyCode.LeftArrow;
    public GameObject label;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = gameObject.GetComponent<SpriteRenderer>();
        sr2 = label.GetComponent<SpriteRenderer>();
        StartCoroutine(StartBlinking());
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey(shootKey) || Input.GetKey(shootKey2))
        {
            SceneManager.LoadScene("SampleScene");
        }
    }

    IEnumerator StartBlinking()
    {
        yield return new WaitForSeconds(1); //However many seconds you want
        sr.enabled = !sr.enabled; //This toggles it
        sr2.enabled = !sr2.enabled;
        StartCoroutine(StartBlinking());
    }
}
