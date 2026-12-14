using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class CookieButMORE : MonoBehaviour
{

    

    public static int CookieCount;
    public TMP_Text CookieDisplay;
    public int InternalCookie;
    public static int MooneyCount;
    public TMP_Text MooneyDisplay;
    public int InternalMooney;

    public bool Victory = false;

    //In the vid he uses an older version of Unity so whenever he uses UnityUI... I have to use TMPro instead
    void Update() 
    {
        InternalCookie = CookieCount;
        CookieDisplay.text = "Cookie: " + InternalCookie;
        InternalMooney = MooneyCount;
        MooneyDisplay.text = "Cookie Crumb (mooney): " + InternalMooney;
        /*
        if (MooneyCount => 100)
        {
            SceneManager.LoadScene("You Win");
        }*/

    }

    
}
