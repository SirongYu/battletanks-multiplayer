using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class EventCode : MonoBehaviour
{

    public void ButtonStart()
    {
        SceneManager.LoadScene("01MenuScene");
    }


    public void ButtonQuit()
    {
        UnityEngine.Application.Quit();
    }



}
