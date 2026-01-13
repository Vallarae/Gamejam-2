using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TimerCountdown : MonoBehaviour
{
    public TextMeshProUGUI countdownText;
    public float countdownTime;
    public float startTime = 10;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        countdownTime = startTime;
    }

    // Update is called once per frame
    void Update()
    {
        countdownText.text = countdownTime.ToString();

        if (countdownTime > 0)
        {
            countdownTime -= Time.deltaTime;
        }
        else
        {
            SceneManager.LoadScene(2);
        }

    }
}
