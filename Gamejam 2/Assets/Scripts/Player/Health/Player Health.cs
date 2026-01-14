using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour {

    public float maxHealth = 20;
    public float playerHealth;

    public bool playerDead = false;

    public Slider playerHealthBar;
    
    public float invincibilityDuration = 0.25f;
    
    private float _invincibilityTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start() {
        playerHealth = maxHealth;
        playerDead = false;
    }

    // Update is called once per frame
    private void Update() {
        UpdateHealthBar();
        UpdateInvincibility();
    }

    private void UpdateHealthBar() {
        if (playerHealth <= 0) {
            SceneManager.LoadScene(2);
        }

        playerHealthBar.value = playerHealth / maxHealth;
    }

    private void UpdateInvincibility() {
        _invincibilityTime -= Time.deltaTime;
    }

    public void Damage(int amount) {
        if (_invincibilityTime > 0) return;
        playerHealth -= amount;
        
        _invincibilityTime = invincibilityDuration;
    }

    public void Heal(int amount)
    {
        if (_invincibilityTime > 0) return;
        playerHealth += amount;
    }
}