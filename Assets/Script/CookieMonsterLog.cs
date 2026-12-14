using UnityEngine;

public class CookieMonsterLog : MonoBehaviour
{

    public GameObject AutoCookie;

    public void StartAutoCookie()
    {
        AutoCookie.SetActive(true);
        CookieButMORE.MooneyCount -= ShiftyGuy.ShiftyGuyValue;
        ShiftyGuy.ShiftyGuyValue *= 2;
        ShiftyGuy.killShiftyGuy = true;
        ShiftyGuy.ShiftPerSec += 1;
        ShiftyGuy.numberOfShiftyGuys += 1;
    }

}
