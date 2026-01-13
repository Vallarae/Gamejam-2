using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{

    public float maxHealth = 20;
    public float playerHealth;

    public bool playerDead = false;

    public Slider playerHealthBar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerHealth = maxHealth;
        playerDead = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (playerHealth > 0)
        {
            playerDead = false;
        }
        else
        {
            playerDead = true;
        }
        
        if (playerDead == true)
        {
            SceneManager.LoadScene(2);
        }

        playerHealthBar.value = playerHealth / maxHealth;

    }
}
