using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ShiftyGuy : MonoBehaviour
{

    public GameObject CloneShiftGuy;
    public GameObject ShiftyGuyy;
    public TMP_Text cloneText;
    public TMP_Text shiftyText;
    public int currentMooney;
    public static int ShiftyGuyValue = 60;
    public static bool killShiftyGuy = false;
    public TMP_Text ShiftyGuyStats;
    public static int numberOfShiftyGuys;
    public static int ShiftPerSec;

    // Update is called once per frame
    void Update()
    {
        currentMooney = CookieButMORE.MooneyCount;
        ShiftyGuyStats.text = "Shifty Guys: " + numberOfShiftyGuys + " @ " + ShiftPerSec + " Per Second";
        cloneText.text = "Buy Shifty Guy - $" + ShiftyGuyValue;
        shiftyText.text = "Buy Shifty Guy - $" + ShiftyGuyValue;
        if (currentMooney >= ShiftyGuyValue)
        {
            CloneShiftGuy.SetActive(false);
            ShiftyGuyy.SetActive(true);
        }
        
        if (killShiftyGuy == true)
        {
            ShiftyGuyy.SetActive(false);
            CloneShiftGuy.SetActive(true);
            killShiftyGuy = false;
        }
    }
}
