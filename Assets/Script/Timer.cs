using Unity;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Timer : MonoBehaviour
{

    public float time;
    public TextMeshProUGUI timerText;

    void Update()
    {
        time += Time.deltaTime;
        timerText.text = Mathf.Floor(time).ToString();
        /*
        if (time = 60)
        {
            SceneManager.LoadScene("You Lose");
        }*/
    }
}
