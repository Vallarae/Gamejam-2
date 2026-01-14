using Player.Controller;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class EXPBar : MonoBehaviour {

    public float maxEXP;
    public float playerEXP;

    public int playerLvl;

    public float speedPerLevel = 1f;
    public float jumpForcePerLevel = 0.1f;
    public int damagePerLevel = 1;
    public float hitboxIncreasePerLevel = 0.1f;
    public float attackCooldownPerLevel = 0.1f;
    public int healthPerLevel = 1;

    public UnityEngine.UI.Slider expBar;
    public TextMeshProUGUI levelText;
    
    private Movement _movement;
    private Combat _combat;
    private PlayerHealth _health;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        playerEXP = 0;
        maxEXP = 10;
        playerLvl = 1;
        
        _movement = GetComponent<Movement>();
        _combat = GetComponent<Combat>();
        _health = GetComponent<PlayerHealth>();
    }

    // Update is called once per frame
    void Update() {
        LevelUp();
        UpdateEXPBar();
    }

    private void LevelUp() {
        if (playerEXP >= maxEXP) {
            playerEXP -= maxEXP;
            maxEXP *= 1.5f;
            playerLvl++;

            _movement.speed += speedPerLevel;
            _movement.jumpForce += jumpForcePerLevel;
            _combat.damage += damagePerLevel;
            _combat.hitboxSize += hitboxIncreasePerLevel;
            _combat.attackCooldownDuration -= attackCooldownPerLevel;
            _health.maxHealth += healthPerLevel;
            _health.Heal(healthPerLevel);
        }
    }

    private void UpdateEXPBar() {
        expBar.value = playerEXP / maxEXP;
        levelText.text = "LVL:" + playerLvl;
    }

    public void AddXP(int amount) {
        playerEXP += amount;
    }

}
