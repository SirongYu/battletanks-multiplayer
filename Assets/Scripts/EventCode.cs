using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


//this scirpt is for start scene and quit game
public class EventCode : MonoBehaviour
{

    public void ButtonStart()
    {
        SceneManager.LoadScene(GlobalConst.MenuScene);
    }


    public void ButtonQuit()
    {
        GameManager.Instance.StopGame();
    }



}
