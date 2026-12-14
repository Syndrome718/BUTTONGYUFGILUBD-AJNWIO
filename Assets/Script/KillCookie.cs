using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class KillCookie : MonoBehaviour
{

    public GameObject textBox;
    public TMP_Text statusBox;

    public void ClickCookieButton()
    {
        if (CookieButMORE.CookieCount == 0)
        {
            statusBox.text = "You broke, boi";
            statusBox.GetComponent<Animation>().Play("status anoiminoim");
        }
        else
        {
            CookieButMORE.CookieCount -= 1;
            CookieButMORE.MooneyCount += 6;
        }

    }

    

   
}
