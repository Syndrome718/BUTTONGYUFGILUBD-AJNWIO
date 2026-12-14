using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoNumNumCookie : MonoBehaviour
{

    public bool CreatingCookie = false;
    public static int CookieIncrease = 1;
    public int InternalIncrease;

    // Update is called once per frame
    void Update()
    {
        CookieIncrease = ShiftyGuy.numberOfShiftyGuys;
        InternalIncrease = CookieIncrease;
        if (CreatingCookie == false)
        {
            CreatingCookie = true;
            StartCoroutine(CreateTheCookie());
        }
    }

    //Creates a time contraint for each instance of the auto cookie so the cookie isnt making cookies in milliseconds
    IEnumerator CreateTheCookie ()
    {
        CookieButMORE.CookieCount += InternalIncrease;
        yield return new WaitForSeconds(1);
        CreatingCookie = false;
    }
}
