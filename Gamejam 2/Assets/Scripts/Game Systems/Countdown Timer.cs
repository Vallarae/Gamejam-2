using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TimerCountdown : MonoBehaviour {
    public TextMeshProUGUI countdownText;
    public float countdownTime;
    public float startTime = 10;

    public static TimerCountdown Instance;

    public void Awake() {
        if (ReferenceEquals(Instance, null)) {
            Instance = this;
        }
        else {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start() {
        countdownTime = startTime;
    }

    // Update is called once per frame
    private void Update() {
        
        double cleanCountdownValue = Mathf.Round(countdownTime * 100);
        cleanCountdownValue = cleanCountdownValue / 100;
        
        countdownText.text = cleanCountdownValue.ToString();

        if (countdownTime > 0) {
            countdownTime -= Time.deltaTime;
        }
        else {
            SceneManager.LoadScene(2);
        }

    }

    public void IncreaseTime(float amount) {
        countdownTime += amount;
    }
}
