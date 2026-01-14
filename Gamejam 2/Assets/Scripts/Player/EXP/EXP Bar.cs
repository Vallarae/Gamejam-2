using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class EXPBar : MonoBehaviour
{

    public float maxEXP;
    public float playerEXP;

    public int playerLvl;

    public UnityEngine.UI.Slider expBar;
    public TextMeshProUGUI levelText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerEXP = 0;
        maxEXP = 10;
        playerLvl = 1;
    }

    // Update is called once per frame
    void Update()
    {
        LevelUp();
        UpdateEXPBar();
    }

    private void LevelUp()
    {
        if (playerEXP >= maxEXP)
        {
            playerEXP = 0;
            maxEXP *= 1.5f;
            playerLvl ++;
        }
    }
    private void UpdateEXPBar()
    {

        expBar.value = playerEXP / maxEXP;
        levelText.text = "LVL:" + playerLvl;
    }
    
        
    
}
